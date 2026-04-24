using FNMES.Utility.Core;
using ServiceStack;
using SqlSugar;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

using System;
using System.Collections.Generic;
using System.Linq;

using System.Text.RegularExpressions;

// \W 匹配所有非单词字符（包括 /, -, ., 空格等），替换为 _


class QuickActivationTool
{
    private const string SECRET_KEY = "GDNE240129";

    static async Task<string> test12()
    {
        throw new NotImplementedException();
        return "success";
    }
    static void Main()
    {
        var rasterTask = test12();

        rasterTask.ContinueWith(t =>
        {
            Console.WriteLine(t.Result);
        }, TaskContinuationOptions.OnlyOnRanToCompletion);

        rasterTask.ContinueWith(t =>
        {
            Console.WriteLine($"AGV光栅队列循环异常{t.Exception?.InnerException}");
        }, TaskContinuationOptions.OnlyOnFaulted);

        Console.ReadKey();
    }

    /// <summary>
    /// 生成临时激活码
    /// </summary>
    static void GenerateTempActivationCode()
    {
        Console.WriteLine("\n--- 生成临时激活码 ---");

        Console.Write("客户名称: ");
        string customer = Console.ReadLine();

        Console.Write("有效期(天): ");
        int days = int.Parse(Console.ReadLine());

        Console.Write("机器码(可空): ");
        string machine = Console.ReadLine();

        var info = new ActivationCode.ActivationInfo
        {
            Customer = customer,
            ExpiryTime = DateTime.Now.AddDays(days),
            MachineCode = machine,
            IsPermanent = false
        };

        string code = ActivationCode.Generate(info, SECRET_KEY);
        Console.WriteLine($"\n✅ 临时激活码生成成功!");
        Console.WriteLine($"有效期: {info.ExpiryTime:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"激活码:\n{code}");
    }

    /// <summary>
    /// 生成永久激活码
    /// </summary>
    static void GeneratePermanentActivationCode()
    {
        Console.WriteLine("\n=== 生成永久激活码 ===");
        Console.WriteLine("警告: 永久激活码无时间限制，请谨慎使用!");
        Console.Write("是否继续? (y/n): ");

        if (Console.ReadLine().ToLower() != "y")
        {
            Console.WriteLine("操作已取消");
            return;
        }

        Console.Write("\n客户名称: ");
        string customer = Console.ReadLine();

        Console.Write("机器码(可空): ");
        string machine = Console.ReadLine();

        // 确认操作
        Console.Write($"\n确认要为 [{customer}] 生成永久激活码? (输入 'YES' 确认): ");
        if (Console.ReadLine() != "YES")
        {
            Console.WriteLine("操作已取消");
            return;
        }

        var info = new ActivationCode.ActivationInfo
        {
            Customer = customer,
            ExpiryTime = DateTime.MaxValue,  // 永久有效
            MachineCode = machine,
            IsPermanent = true
        };

        string code = ActivationCode.Generate(info, SECRET_KEY);
        Console.WriteLine($"\n✅ 永久激活码生成成功!");
        Console.WriteLine($"客户: {info.Customer}");
        Console.WriteLine($"有效期: 永久有效");
        Console.WriteLine($"激活码:\n{code}");

        // 记录日志
        Console.WriteLine($"\n生成时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine("⚠️ 请妥善保管此激活码!");
    }

    /// <summary>
    /// 验证激活码
    /// </summary>
    static void ValidateActivationCode()
    {
        Console.Write("\n激活码: ");
        string inputCode = Console.ReadLine();

        Console.Write("机器码(可空): ");
        string checkMachine = Console.ReadLine();

        var result = ActivationCode.Validate(inputCode, SECRET_KEY, checkMachine);

        if (result.Success)
        {
            if (result.Info?.IsPermanent == true)
            {
                Console.WriteLine($"✅ 永久激活码有效!");
            }
            else
            {
                Console.WriteLine($"✅ 临时激活码有效!");
            }
            Console.WriteLine($"客户: {result.Info?.Customer}");

            if (result.Info?.IsPermanent == true)
            {
                Console.WriteLine($"有效期: 永久有效");
            }
            else
            {
                Console.WriteLine($"有效期至: {result.Info?.ExpiryTime:yyyy-MM-dd HH:mm:ss}");
            }

            if (!string.IsNullOrEmpty(result.Info?.MachineCode))
            {
                Console.WriteLine($"绑定机器: {result.Info.MachineCode}");
            }
        }
        else
        {
            Console.WriteLine($"❌ 验证失败: {result.Message}");
        }
    }
}

/// <summary>
/// 激活码管理器
/// </summary>
public static class ActivationCode
{
    private const int KeySize = 256; // AES-256
    private const int IVSize = 128;  // AES块大小
    private const int SaltSize = 16; // 盐值大小

    /// <summary>
    /// 激活信息
    /// </summary>
    public class ActivationInfo
    {
        /// <summary>客户名称</summary>
        public string Customer { get; set; } = "";

        /// <summary>过期时间</summary>
        public DateTime ExpiryTime { get; set; }

        /// <summary>机器码（可空）</summary>
        public string MachineCode { get; set; } = "";

        /// <summary>是否永久有效</summary>
        public bool IsPermanent { get; set; } = false;

        /// <summary>产品版本</summary>
        public string Version { get; set; } = "1.0.0";

        /// <summary>功能模块（可选）</summary>
        public List<string> Features { get; set; } = new List<string>();

        /// <summary>扩展数据（可选）</summary>
        public Dictionary<string, string> Extensions { get; set; } = new Dictionary<string, string>();
    }

    /// <summary>
    /// 生成激活码
    /// </summary>
    /// <param name="info">激活信息</param>
    /// <param name="secretKey">密钥（保密）</param>
    /// <returns>激活码</returns>
    public static string Generate(ActivationInfo info, string secretKey)
    {
        if (info == null) throw new ArgumentNullException(nameof(info));
        if (string.IsNullOrEmpty(secretKey)) throw new ArgumentException("密钥不能为空");

        try
        {
            // 如果是永久激活码，设置最大过期时间
            if (info.IsPermanent)
            {
                info.ExpiryTime = DateTime.MaxValue;
            }

            // 添加时间戳，防止重放攻击
            info.Extensions["Timestamp"] = DateTime.UtcNow.Ticks.ToString();
            info.Extensions["Nonce"] = Guid.NewGuid().ToString("N");
            info.Extensions["IsPermanent"] = info.IsPermanent.ToString();

            // 序列化激活信息
            string json = JsonSerializer.Serialize(info, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            // 添加数据完整性校验
            string jsonWithHash = AddDataHash(json, secretKey);

            // 加密数据
            return Encrypt(jsonWithHash, secretKey);
        }
        catch (Exception ex)
        {
            throw new Exception($"生成激活码失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 验证和解析激活码
    /// </summary>
    /// <param name="activationCode">激活码</param>
    /// <param name="secretKey">密钥（和生成时一致）</param>
    /// <param name="machineCode">机器码（可选，用于绑定验证）</param>
    /// <returns>解析结果</returns>
    public static (bool Success, ActivationInfo? Info, string Message)
        Validate(string activationCode, string secretKey, string machineCode = null)
    {
        secretKey = "GDNE240129";
        if (string.IsNullOrEmpty(activationCode))
            return (false, null, "激活码不能为空");

        if (string.IsNullOrEmpty(secretKey))
            return (false, null, "密钥不能为空");

        try
        {
            // 解密数据
            string decryptedData = Decrypt(activationCode, secretKey);

            // 验证数据完整性
            if (!VerifyDataHash(decryptedData, secretKey))
                return (false, null, "激活码数据完整性校验失败");

            // 移除哈希部分，获取原始JSON
            int hashSeparator = decryptedData.LastIndexOf('|');
            if (hashSeparator == -1)
                return (false, null, "激活码格式错误");

            string json = decryptedData.Substring(0, hashSeparator);

            // 反序列化
            var info = JsonSerializer.Deserialize<ActivationInfo>(json, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            if (info == null)
                return (false, null, "激活码解析失败");

            // 检查是否为永久激活码
            bool isPermanent = false;
            if (info.Extensions.ContainsKey("IsPermanent"))
            {
                bool.TryParse(info.Extensions["IsPermanent"], out isPermanent);
            }
            info.IsPermanent = isPermanent || info.ExpiryTime == DateTime.MaxValue;

            // 检查过期时间（永久激活码不过期检查）
            if (!info.IsPermanent && DateTime.Now > info.ExpiryTime)
                return (false, info, $"激活码已过期，有效期至：{info.ExpiryTime:yyyy-MM-dd HH:mm:ss}");

            // 检查机器码绑定
            if (!string.IsNullOrEmpty(machineCode) &&
                !string.IsNullOrEmpty(info.MachineCode) &&
                !machineCode.Equals(info.MachineCode, StringComparison.OrdinalIgnoreCase))
                return (false, info, "激活码与当前机器不匹配");

            return (true, info, "激活码验证通过");
        }
        catch (CryptographicException)
        {
            return (false, null, "激活码无效（密钥不匹配）");
        }
        catch (FormatException)
        {
            return (false, null, "激活码格式错误");
        }
        catch (Exception ex)
        {
            return (false, null, $"激活码验证失败: {ex.Message}");
        }
    }

    #region 私有方法

    /// <summary>
    /// 加密数据
    /// </summary>
    private static string Encrypt(string plainText, string secretKey)
    {
        // 生成随机盐值
        byte[] salt = new byte[SaltSize];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        // 从密钥和盐值生成密钥
        using (var deriveBytes = new Rfc2898DeriveBytes(secretKey, salt, 10000, HashAlgorithmName.SHA256))
        {
            byte[] key = deriveBytes.GetBytes(KeySize / 8);
            byte[] iv = deriveBytes.GetBytes(IVSize / 8);

            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var encryptor = aes.CreateEncryptor())
                {
                    byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                    byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                    // 组合：盐值 + 密文
                    byte[] result = new byte[SaltSize + cipherBytes.Length];
                    Buffer.BlockCopy(salt, 0, result, 0, SaltSize);
                    Buffer.BlockCopy(cipherBytes, 0, result, SaltSize, cipherBytes.Length);

                    return Convert.ToBase64String(result);
                }
            }
        }
    }

    /// <summary>
    /// 解密数据
    /// </summary>
    private static string Decrypt(string cipherText, string secretKey)
    {
        byte[] cipherBytes = Convert.FromBase64String(cipherText);

        if (cipherBytes.Length < SaltSize)
            throw new ArgumentException("无效的密文");

        // 提取盐值和密文
        byte[] salt = new byte[SaltSize];
        byte[] encryptedBytes = new byte[cipherBytes.Length - SaltSize];

        Buffer.BlockCopy(cipherBytes, 0, salt, 0, SaltSize);
        Buffer.BlockCopy(cipherBytes, SaltSize, encryptedBytes, 0, encryptedBytes.Length);

        // 从密钥和盐值生成密钥
        using (var deriveBytes = new Rfc2898DeriveBytes(secretKey, salt, 10000, HashAlgorithmName.SHA256))
        {
            byte[] key = deriveBytes.GetBytes(KeySize / 8);
            byte[] iv = deriveBytes.GetBytes(IVSize / 8);

            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var decryptor = aes.CreateDecryptor())
                {
                    byte[] plainBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
                    return Encoding.UTF8.GetString(plainBytes);
                }
            }
        }
    }

    /// <summary>
    /// 添加数据哈希用于完整性验证
    /// </summary>
    private static string AddDataHash(string data, string secretKey)
    {
        using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey)))
        {
            byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return $"{data}|{Convert.ToBase64String(hash)}";
        }
    }

    /// <summary>
    /// 验证数据完整性
    /// </summary>
    private static bool VerifyDataHash(string dataWithHash, string secretKey)
    {
        int separatorIndex = dataWithHash.LastIndexOf('|');
        if (separatorIndex == -1) return false;

        string data = dataWithHash.Substring(0, separatorIndex);
        string storedHash = dataWithHash.Substring(separatorIndex + 1);

        using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey)))
        {
            byte[] computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            string computedHashString = Convert.ToBase64String(computedHash);

            return storedHash.Equals(computedHashString, StringComparison.Ordinal);
        }
    }
    #endregion 私有方法
}