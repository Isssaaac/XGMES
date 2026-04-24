using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Markup;
using FluentFTP.Helpers;
using JinianNet.JNTemplate.Nodes;
using Microsoft.Win32;
using POmronFinsTCP.Net;
using Org.BouncyCastle.Crypto.Paddings;
using ServiceStack;
using SqlSugar;
using FNMES.Utility.Logs;

namespace FNMES.Utility.PLC
{
    [PLCCategory("OmronFinsTCP")]
    public class OmronFinsTCPPLC : PLCBase,IDisposable
    {
        private EtherNetPLC PlcLink;
        private readonly object _lock = new object();

        private const int READ_INTERVAL = 100;
        private const int RECONNECT_DELAY = 500;
        private SemaphoreSlim semaphoreSlim;
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();

        private object _valueLock = new object();


        //这里启用循环读取
        public override void startTask()
        {
            semaphoreSlim = new SemaphoreSlim(1, 1);
            LogHelper.Info($"{Para.Name}准备启动后台读取任务");
            task = Task.Factory.StartNew(
                async () => await AlwaysReadAsync(_cts.Token),
                _cts.Token,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default
            ).Unwrap(); 
        }
        
        //循环读取所有寄存器
        public async Task AlwaysReadAsync(CancellationToken cancellationToken)
        {
            short start;
            short length;
            
            GetMinMaxReg(out start, out length);
            short[] originalVal = new short[length];
            refreshValues(start, originalVal);
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(READ_INTERVAL);
                    if (initDone)
                    {
                        await semaphoreSlim.WaitAsync();
                        GetMinMaxReg(out start, out length);
                        string startReg = "D" + start.ToString();
                        short[] val = new short[length];
                        if (length > 0)
                        {
                            result = PlcLink.ReadWords(startReg, length, out val) >= 0;
                            refreshValues(start, val);
                        }
                        else
                            continue;
                        if (!result)
                        {
                            LogHelper.Info($"{Para.Name}读取失败，准备重连");
                            LogHelper.Error($"{Para.Name}读取失败，准备重连");
                            await ReconnectAsync(cancellationToken);
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Error($"{Para.Name}读取plc发生异常",ex);
                    LogHelper.Info($"{Para.Name}任务发生异常",ex);
                }
                finally
                {
                    semaphoreSlim.Release(); // 确保释放信号量  
                }
            }
        }

        private async Task ReconnectAsync(CancellationToken cancellationToken)
        {
            try
            {
                LogHelper.Info($"{Para.Name}正在重连");
                Close();
                await Task.Delay(RECONNECT_DELAY);
                Open();
            }
            catch (Exception ex)
            {
                LogHelper.Info($"{Para.Name}重连失败",ex);
            }
        }

        public class Segment
        {
            public int start;
            public int length;
        }
        //获取最大最小寄存器，用于所有寄存器批量读取
        private void GetMinMaxReg(out short start, out short length)
        {
            List<short> registerNum = new List<short>();
            foreach (var e in Para.MemoryList)
            {
                var num = e.Address.RemovePrefix("D");
                if (short.TryParse(num, out short numResult))
                {
                    registerNum.Add((short)numResult);
                    registerNum.Add((short)(numResult +  e.Length));
                }
            }
            if (registerNum.Count > 0)
            {
                start = registerNum.Min();
                length = (short)(registerNum.Max() - registerNum.Min() + 1);
                length = length > 1000 ? (short)1000 : length;
            }
            else
            {
                start = 0;
                length = 0;
            }
            
        }
        //用将值赋值到字典中
        private void refreshValues(short start, short[] val)
        {
            Dictionary<string, Segment> regNameAndRegNum = new  Dictionary<string, Segment>();
            foreach (var e in Para.MemoryList)
            {
                var num = e.Address.RemovePrefix("D");
                if (int.TryParse(num, out int reg))
                {
                    regNameAndRegNum[e.Name] = new Segment() { start = reg, length = e.Length };
                }
            }
            lock(_valueLock)
            {
                foreach (var e in regNameAndRegNum)
                {
                    int index = e.Value.start - start;
                    values[e.Key] = val.Skip(index).Take(e.Value.length).ToList();
                }
            }
        }

        public new OmronFinsTCPPara Para
        {
            get
            {
                if (base.Para.GetType() == typeof(OmronFinsTCPPara))
                {
                    return (OmronFinsTCPPara)base.Para;
                }
                else
                {
                    return OmronFinsTCPPara.DefaultParam();
                }
            }
            set => base.Para = value;
        }

        private bool _isOpen;
        public override bool IsOpen
        {
            get
            {
                if (PlcLink != null)
                {
                    return _isOpen;
                }
                else
                {
                    return false;
                }
            }
            set
            {
                _isOpen = value;
                OnIsOpenChanged();
            }
        }

        public OmronFinsTCPPLC()
        {
            Para = OmronFinsTCPPara.DefaultParam();
            IsOpen = false;
        }

       

        public override bool Open()
        {
            if (IsOpen)
            {
                PlcLink.Close();
                IsOpen = false;
            }
            try
            {
                LogHelper.Info($"{Para.Name}正在连接");
                PlcLink = new EtherNetPLC();
                if (PlcLink.Link(Para.IP, (short)Para.Port, Para.TimeOut) == 0)
                {
                    LogHelper.Info($"{Para.Name}连接成功");
                    IsOpen = true;
                    return true;
                }
                else
                {
                    LogHelper.Info($"{Para.Name}连接失败");
                    IsOpen = false;
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            finally {
                initDone = true;
            }
        }

        public override bool Close()
        {
            try
            {
                if (PlcLink != null && IsOpen)
                {
                    PlcLink.Close();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                IsOpen = false;
            }
        }

        public override void Update(string IP,int Port)
        {
            try
            {
                lock (_lock)
                {
                    Para.IP = IP;
                    Para.Port = Port;
                    Open();
                }
            }
            catch (Exception ex)
            {
            }
        }

        public override void Dispose()
        {
            try
            {
                if (IsOpen)
                {
                    Close();
                }
            }
            catch
            { }
            finally
            {
                PlcLink = null;
                base.Dispose();
            }
        }

        //写只锁，不重连
        private bool Write<TInput>(string memoryName, TInput value)
        {
            var array = Array.CreateInstance(value.GetType(), 1);
            array.SetValue(value, 0);
            Type type = value.GetType();

            switch (type.ToString())
            {
                case "System.Int32":
                    break;
                case "System.Int16":
                    break;
                case "System.Single":
                    break;
                case "System.Double":
                    break;
                case "System.String":
                    break;
                default:
                    throw new NotSupportedException($"不支持输入值value格式<{value.GetType().ToString()}>");
            }
            if (!Para.IndexMemoryList(memoryName, out MemorySetting memory))
            {
                return false;
            }
            var method = typeof(OmronFinsTCPPLC).GetMethod("WriteValue", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).MakeGenericMethod(type);
            return (bool)method.Invoke(this, new object[] { memory, array });
          
        }

        private bool Write<TInput>(string memoryName, TInput[] value) where TInput : IConvertible
        {
            switch (value[0].GetTypeCode())
            {
                case TypeCode.Int32:
                    break;
                case TypeCode.Int16:
                    break;
                case TypeCode.Single:
                    break;
                case TypeCode.Double:
                    break;
                default:
                    throw new NotSupportedException($"不支持输入值value格式<{value[0].GetTypeCode().ToString()}>");
            }
            if (!Para.IndexMemoryList(memoryName, out MemorySetting memory))
            {
                return false;
            }
            return Write(memoryName, value);
        }

        public override bool Write(string memoryName, short value)
        {
            return Write(memoryName, value);
        }

        public override bool Write(string memoryName, short[] value)
        {
            return Write(memoryName, value);
        }

        public override bool Write(string memoryName, int value)
        {
            return Write(memoryName, value);
        }

        public override bool Write(string memoryName, int[] value)
        {
            return Write(memoryName, value);
        }

        public override bool Write(string memoryName, double value)
        {
            return Write(memoryName, value);
        }

        public override bool Write(string memoryName, double[] value)
        {
            return Write(memoryName, value);
        }

        public override bool Write(string memoryName, float value)
        {
            return Write(memoryName, value);
        }

        public override bool Write(string memoryName, float[] value)
        {
            return Write(memoryName, value);
        }

        public override bool Write(string memoryName, string value)
        {
            return Write(memoryName, value);
        }

        private bool Read<TValue>(string memoryName, out TValue value) where TValue : IConvertible
        {
            switch (Type.GetTypeCode(typeof(TValue)))
            {
                case TypeCode.Int32:
                    break;
                case TypeCode.Int16:
                    break;
                case TypeCode.Single:
                    break;
                case TypeCode.Double:
                    break;
                case TypeCode.String:
                    break;
                default:
                    throw new NotSupportedException($"不支持读取value格式<{Type.GetTypeCode(typeof(TValue)).ToString()}>");
            }
            TValue[] arr;
            if (!Para.IndexMemoryList(memoryName, out MemorySetting memory))
            {
                value = default(TValue);
                return false;
            }
            bool result = ReadValue(memory, out arr);
            if (result)
            {
                value = arr[0];
            }
            else 
            {
                value = default(TValue);
            }
            return result;
        }

        private bool Read<TValue>(string memoryName, out TValue[] value) where TValue : IConvertible
        {
            switch (Type.GetTypeCode(typeof(TValue)))
            {
                case TypeCode.Int32:
                    break;
                case TypeCode.Int16:
                    break;
                case TypeCode.Single:
                    break;
                case TypeCode.Double:
                    break;
                defalut:
                    throw new NotSupportedException($"不支持读取value格式<{Type.GetTypeCode(typeof(TValue)).ToString()}>");
            }
            MemorySetting memory;
            if (!Para.IndexMemoryList(memoryName, out memory))
            {
                value = null;
                return false;
            }
            return ReadValue<TValue>(memory, out value);
        }

        public override bool Read(string memoryName, out short value)
        {
            return Read(memoryName, out value);
        }

        public override bool Read(string memoryName, out short[] value)
        {
            return Read(memoryName, out value);
        }

        public override bool Read(string memoryName, out int value)
        {
            return Read(memoryName, out value);
        }

        public override bool Read(string memoryName, out int[] value)
        {
            return Read(memoryName, out value);
        }

        public override bool Read(string memoryName, out float value)
        {
            return Read(memoryName, out value);
        }

        public override bool Read(string memoryName, out float[] value)
        {
            return Read(memoryName, out value);
        }

        public override bool Read(string memoryName, out double value)
        {
            return Read(memoryName, out value);
        }

        public override bool Read(string memoryName, out double[] value)
        {
            return Read(memoryName, out value);
        }

        public override bool Read(string memoryName, out string value)
        {
            return Read(memoryName, out value);
        }

        /// <summary>
        /// 写入PLC值，
        /// </summary>
        /// <param name="memoryName">写入地址名</param>
        /// <param name="value">写入值，只支持i16，i32，single，double，string</param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        private bool WriteValue<TInput>(MemorySetting memory, TInput[] value) where TInput : IConvertible //ValueType
        {
            var type = typeof(TInput);
            if (!(type == typeof(int) || type == typeof(short) || type == typeof(float) || type == typeof(double) || type == typeof(string)))
            {
                var ex = new NotSupportedException($"无效的写入类型{typeof(TInput)}!");
                return false;
            }
            TInput[] tmpValues = value;
            try {
                if (PlcLink != null && IsOpen)
                {
                    int w_length = 0;
                    byte[] w_bytes = new byte[0];

                    switch (memory.RegisterType)
                    {
                        case RegisterType.Int32:
                            w_length = memory.Length * 2;
                            for (int i = 0; i < tmpValues.Length; i++)
                            {
                                if (CanConvertTo<int>(tmpValues[i]))
                                {
                                    foreach (var elem in BitConverter.GetBytes(tmpValues[i].ToInt32(null)))
                                    {
                                        w_bytes = w_bytes.Append(elem).ToArray();
                                    }
                                }
                                else 
                                {
                                    w_bytes = w_bytes.Concat<byte>(new byte[4]).ToArray();
                                }
                            }
                            break;
                        case RegisterType.Single:
                            w_length = memory.Length * 2;
                            for (int i = 0; i < tmpValues.Length; i++)
                            {
                                if (CanConvertTo<float>(tmpValues[i]))
                                {
                                    foreach (var elem in BitConverter.GetBytes(tmpValues[i].ToSingle(null)))
                                    {
                                        w_bytes = w_bytes.Append(elem).ToArray();
                                    }
                                }
                                else
                                {
                                    w_bytes = w_bytes.Concat<byte>(new byte[4]).ToArray();
                                }
                            }
                            break;
                        case RegisterType.Int16:
                            w_length = memory.Length * 1;
                            for (int i = 0; i < tmpValues.Length; i++)
                            {
                                if (CanConvertTo<short>(tmpValues[i]))
                                {
                                    foreach (var elem in BitConverter.GetBytes(tmpValues[i].ToInt16(null)))
                                    {
                                        w_bytes = w_bytes.Append(elem).ToArray();
                                    }
                                }
                                else
                                {
                                    w_bytes = w_bytes.Concat<byte>(new byte[2]).ToArray();
                                }
                            }
                            break;
                        case RegisterType.Double:
                            w_length = memory.Length * 4;
                            for (int i = 0; i < tmpValues.Length; i++)
                            {
                                if (CanConvertTo<double>(tmpValues[i]))
                                {
                                    foreach (var elem in BitConverter.GetBytes(tmpValues[i].ToDouble(null)))
                                    {
                                        w_bytes = w_bytes.Append(elem).ToArray();
                                    }
                                }
                                else
                                {
                                    w_bytes = w_bytes.Concat<byte>(new byte[8]).ToArray();
                                }
                            }
                            break;

                        case RegisterType.String:
                            w_length = memory.Length * 1;
                            char[] chars = (tmpValues[0].ToString(null)).ToCharArray();
                            w_bytes = new byte[w_length * 2];
                            if (chars.Length > memory.Length)
                            {
                                Array.Resize(ref chars, memory.Length);
                            }
                            for (int i = 0; i < chars.Length; i++)
                            {
                                byte[] tmp = BitConverter.GetBytes(chars[i]);
                                w_bytes[i * 2] = tmp[0];
                                w_bytes[i * 2 + 1] = tmp[1];
                            }
                            break;
                    }
                    short[] data = new short[w_length];
                    for (int i = 0; i < data.Length; i++)
                    {
                        data[i] = BitConverter.ToInt16(w_bytes, 2 * i);
                    }
                    lock (_lock)
                    {
                        if (0 == PlcLink.WriteWords(memory.Address, (short)data.Length, data))
                        {
                            return true;
                        }
                        else {
                            IsOpen = false;
                        }
                    }
                }
                return false;
            }
            catch (Exception e)
            {
                LogHelper.Error($"{memory.Name}|{memory.Address}写入失败", e);
                return false;
            }
        }

        public bool ReadRegister(string register, int length, out short[] data)
        {
            var ret =  PlcLink.ReadWords(register, (short)length, out data);
            return ret >= 0;
        }

        public bool WriteRegister(string register, int length, short[] data)
        {
            var ret = PlcLink.WriteWords(register, (short)length, data);
            return ret >= 0;
        }

        private bool ReadValue<TValue>(MemorySetting memory, out TValue[] value) where TValue : IConvertible
        {
            short[] data = new short[0];
            byte[] bytes = new byte[0];
            short result = 0;
            try
            {
                if (PlcLink != null && IsOpen)
                {
                    lock (_lock)
                    {
                        switch (memory.RegisterType)
                        {
                            case RegisterType.Int16:
                                result += PlcLink.ReadWords(memory.Address, (short)memory.Length, out data);
                                break;
                            case RegisterType.Int32:
                                result += PlcLink.ReadWords(memory.Address, (short)(memory.Length * 2), out data);
                                break;
                            case RegisterType.Single:
                                result += PlcLink.ReadWords(memory.Address, (short)(memory.Length * 2), out data);
                                break;
                            case RegisterType.Double:
                                result += PlcLink.ReadWords(memory.Address, (short)(memory.Length * 4), out data);
                                break;
                            case RegisterType.String:
                                result += PlcLink.ReadWords(memory.Address, (short)memory.Length, out data);
                                break;
                        }
                    }
                    if (result == 0) //读取失败，会返回-1
                    {
                        foreach (var elm in data)
                        {
                            foreach (var a in BitConverter.GetBytes(elm))
                            {
                                bytes = bytes.Append(a).ToArray();
                            }
                        }
                    }
                    else
                    {
                        IsOpen = false;
                        value = null;
                        return false;
                    }
                    value = new TValue[memory.Length];
                    switch (memory.RegisterType)
                    {
                        case RegisterType.Int16:
                            for (int i = 0; i < memory.Length; i++)
                            {
                                IConvertible t1 = BitConverter.ToInt16(bytes, i * 2);  //涉及到装拆箱，会降低效率
                                try
                                {
                                    value[i] = (TValue)t1.ToType(typeof(TValue), null);
                                }
                                catch
                                {
                                    value[i] = default(TValue);
                                }
                            }
                            break;
                        case RegisterType.Int32:
                            for (int i = 0; i < memory.Length; i++)
                            {
                                IConvertible t2 = BitConverter.ToInt32(bytes, i * 4);  //涉及到装拆箱，会降低效率//增加类型判断，因为数值型不能强转为string
                                try
                                {
                                    value[i] = (TValue)t2.ToType(typeof(TValue), null);
                                }
                                catch
                                {
                                    value[i] = default(TValue);
                                }
                            }
                            break;
                        case RegisterType.Single:
                            for (int i = 0; i < memory.Length; i++)
                            {
                                IConvertible t3 = (decimal)BitConverter.ToSingle(bytes, i * 4);  //涉及到装拆箱，会降低效率
                                //防止精度丢失，所以统一转成decimal，后续无论使用double还是float，均不会出现丢失精度
                                try
                                {
                                    value[i] = (TValue)t3.ToType(typeof(TValue), null);
                                }
                                catch
                                {
                                    value[i] = default(TValue);
                                }
                            }
                            break;
                        case RegisterType.Double:
                            for (int i = 0; i < memory.Length; i++)
                            {
                                IConvertible t4 = (decimal)BitConverter.ToDouble(bytes, i * 8);  //涉及到装拆箱，会降低效率
                                try
                                {
                                    value[i] = (TValue)t4.ToType(typeof(TValue), null);
                                }
                                catch
                                {
                                    value[i] = default(TValue);
                                }
                            }
                            break;
                        case RegisterType.String:

                            object t = Encoding.UTF8.GetString(bytes).Replace("\0", "");
                            //object t = BitConverter.ToString(bytes, 0);  
                            try
                            {
                                value[0] = (TValue)t;
                            }
                            catch
                            {
                                value[0] = default(TValue);
                            }
                            break;
                    }
                    return true;
                }
                else
                {
                    value = null;
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error($"{memory.Name}|{memory.Address}读取失败", ex);
                IsOpen = false;
                value = null;
                return false;
            }
        }

        public override Dictionary<string, List<short>> getValues()
        {
            lock (_valueLock)
            {
                return values;
            }
        }
    }
}
