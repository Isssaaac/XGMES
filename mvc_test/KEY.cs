// KEY.cs
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

/// <summary>
/// 激活码管理器 - 客户端验证版本
/// 用于在客户现场部署，只包含验证功能
/// </summary>
public class KEY
{
    private const int KeySize = 256; // AES-256
    private const int IVSize = 128;  // AES块大小
    private const int SaltSize = 16; // 盐值大小
    private const string SECRET_KEY = "GDNE240129"; // 与生成端保持一致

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

        /// <summary>
        /// 获取有效期状态
        /// </summary>
        public string GetExpiryStatus()
        {
            if (IsPermanent)
                return "永久有效";
            else if (DateTime.Now > ExpiryTime)
                return $"已过期 ({ExpiryTime:yyyy-MM-dd})";
            else
                return $"有效期至: {ExpiryTime:yyyy-MM-dd}";
        }
    }

    /// <summary>
    /// 验证激活码
    /// </summary>
    /// <param name="activationCode">激活码</param>
    /// <param name="machineCode">机器码（可选，用于绑定验证）</param>
    /// <returns>验证结果</returns>
    public static (bool Success, ActivationInfo? Info, string Message)
        Validate(string activationCode, string machineCode = null)
    {
        if (string.IsNullOrEmpty(activationCode))
            return (false, null, "激活码不能为空");

        try
        {
            // 解密数据
            string decryptedData = Decrypt(activationCode, SECRET_KEY);

            // 验证数据完整性
            if (!VerifyDataHash(decryptedData, SECRET_KEY))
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

    /// <summary>
    /// 获取激活码详细信息
    /// </summary>
    public static (bool Success, string Info, string Message)
        GetActivationInfo(string activationCode)
    {
        var result = Validate(activationCode);

        if (!result.Success)
            return (false, "", result.Message);

        var info = result.Info!;
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== 激活码信息 ===");
        sb.AppendLine($"客户: {info.Customer}");
        sb.AppendLine($"状态: {(info.IsPermanent ? "永久有效" : "临时激活")}");
        sb.AppendLine($"有效期: {(info.IsPermanent ? "永久" : info.ExpiryTime.ToString("yyyy-MM-dd HH:mm:ss"))}");

        if (!string.IsNullOrEmpty(info.MachineCode))
            sb.AppendLine($"绑定机器: {info.MachineCode}");

        sb.AppendLine($"版本: {info.Version}");

        if (info.Extensions.ContainsKey("Timestamp") && long.TryParse(info.Extensions["Timestamp"], out long ticks))
        {
            var genTime = new DateTime(ticks, DateTimeKind.Utc).ToLocalTime();
            sb.AppendLine($"生成时间: {genTime:yyyy-MM-dd HH:mm:ss}");
        }

        return (true, sb.ToString(), "获取成功");
    }

    #region 私有加密解密方法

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

    #endregion
}