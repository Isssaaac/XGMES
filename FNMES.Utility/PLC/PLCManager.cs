using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using FNMES.Utility.Logs;
using System.Diagnostics;
using POmronFinsTCP.Net;
using log4net.Repository.Hierarchy;

namespace FNMES.Utility.PLC
{
    public static class PLCManager
    { 
        public static List<PLCParaBase> Paras { get; set; }
        public static Dictionary<string, PLCBase> PLCs = new Dictionary<string, PLCBase>();
        public static Dictionary<string, int> types = new Dictionary<string, int>();

        public static readonly Dictionary<string, Type> PLCCategoryCollection = new Dictionary<string, Type>();
        private static bool _configFlag = false;
        private static readonly List<Task> OpenPLCTaskList = new List<Task>();
        private static readonly object PLC_lock = new object();

        private static string FilePath { get; set; }

        static PLCManager()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            foreach (var type in assembly.GetTypes())
            {
                PLCCategoryAttribute attr = (PLCCategoryAttribute)type.GetCustomAttribute(typeof(PLCCategoryAttribute));
                if (attr != null)
                    PLCCategoryCollection.Add(attr.Name, type);
            }
        }

        public static void startTask()
        {
            foreach (var plc in PLCs)
            {
                plc.Value.startTask();
            }
        }

        public static void AddTypes(string name,int typeCode)
        {
            types[name] = typeCode;
        }

        public static int GetType(string name)
        {
            if (types.TryGetValue(name, out var type))
                return type;
            else
                return -1;
        }

        public static bool OpenningAllDone()
        {
            Stopwatch sw = Stopwatch.StartNew();
            bool done = true;
            do
            {
                done = true;
                foreach (var task in OpenPLCTaskList)
                {
                    done &= (task.Status == TaskStatus.RanToCompletion);
                }
            }
            while (sw.ElapsedMilliseconds < 5000 && !done);
            sw.Stop();

            return done;
        }

        /// <summary>
        /// 在这个函数PLC就已经打开
        /// </summary>
        /// <param name="plc"></param>
        /// <returns></returns>
        public static bool AddPLC(PLCBase plc)
        {
            //name是plc参数里面保存的name
            PLCs.Add(plc.ToString(), plc);
            //加入后就开始异步连接
            OpenPLCTaskList.Add(Task.Run(() => plc.Open()));
            return true;
        }

        /// <summary>
        /// 在这个函数PLC就已经打开
        /// </summary>
        /// <param name="plc"></param>
        /// <returns></returns>
        public static bool RemovePLC(string name)
        {
            PLCs[name].Close();
            PLCs.Remove(name);
            return true;
        }

        /// <summary>
        /// 在这个函数PLC就已经打开
        /// </summary>
        /// <param name="plc"></param>
        /// <returns></returns>
        public static bool UpdatePLC(string name , string IP,int Port)
        {
            PLCs[name].Update(IP, Port);
            return true;
        }

        public static TPLC Get<TPLC>(string name) where TPLC : PLCBase 
        { 
            return PLCs[name] as TPLC; 
        }

        public static PLCBase CreatePLC(string plcCategory, string name, string desc)
        {
            Type type;
            if ((!PLCCategoryCollection.TryGetValue(plcCategory,out type)))
            {
                return null;
            }
            try
            {
                PLCBase plc = (PLCBase)Activator.CreateInstance(type, new object[] { name, desc });
                AddPLC(plc);
                return plc;
            }
            catch (Exception e)
            {
                return null;
            }
        }
        
        public static string GetPLCAskWipInHand(string registerStart)
        {
            return $"{registerStart}_PLC请求上料握手";
        }

        public static string GetPLCAskWipInBusy(string registerStart)
        {
            return $"{registerStart}_PLC请求上料BUSY";
        }

        //出料不需要类型交互
        public static string PLCAskWipInType(string registerStart)
        {
            return $"{registerStart}_PLC请求上料类型";
        }

        //涂胶机/堆叠需要用
        public static string PLCAskWipInProcess(string registerStart)
        {
            return $"{registerStart}_PLC请求上料工序";
        }

        public static string GetPLCAskWipOutHand(string registerStart)
        {
            return $"{registerStart}_PLC请求岀料握手";
        }

        public static string GetPLCAskWipOutBusy(string registerStart)
        {
            return $"{registerStart}_PLC请求出料BUSY";
        }

        //该信号复位了就代表PLC已经允许
        public static string GetAgvAskEnter(string registerStart)
        {
            return $"{registerStart}_Agv请求进入";
        }

        //该信号复位了就代表PLC已经允许
        public static string GetAgvAskLeave(string registerStart)
        {
            return $"{registerStart}_Agv请求出去";
        }

        public static string GetAgvIsEntered(string registerStart)
        {
            return $"{registerStart}_Agv已进入";
        }

        public static string GetAgvIsLeft(string registerStart)
        {
            return $"{registerStart}_Agv已出去";
        }

        //在agv询问最后目的地时候用
        public static bool GetFinalTargets(string registerStart,out List<string> hands,out List<string> busys,out List<string> types, out List<string> processes)
        {
            bool ret = false;
            hands = new List<string>();
            busys = new List<string>();
            types = new List<string>();
            processes = new List<string>();
            try
            {
                lock (PLC_lock)
                {

                    foreach (var plc in PLCs)
                    {
                        var hand = plc.Value.Para.MemoryList.Where(it => it.Name.StartsWith(registerStart) && it.Name.EndsWith("_PLC请求上料握手")).Select(it => it.Name).ToList();
                        hands.AddRange(hand);
                        var busy = plc.Value.Para.MemoryList.Where(it => it.Name.StartsWith(registerStart) && it.Name.EndsWith("_PLC请求上料BUSY")).Select(it => it.Name).ToList();
                        busys.AddRange(busy);
                        var type = plc.Value.Para.MemoryList.Where(it => it.Name.StartsWith(registerStart) && it.Name.EndsWith("_PLC请求上料类型")).Select(it => it.Name).ToList();
                        types.AddRange(type);
                        var process = plc.Value.Para.MemoryList.Where(it => it.Name.StartsWith(registerStart) && it.Name.EndsWith("_PLC请求上料工序")).Select(it => it.Name).ToList();
                        processes.AddRange(process);
                    }
                }
                if (hands?.Count == 0 || busys?.Count == 0 || types?.Count == 0 || hands?.Count != busys?.Count || hands?.Count != types?.Count || processes?.Count != types?.Count)
                    return false;
            }
            catch (Exception e)
            {
                return false;
            }
            return true;
        }
        
        //写入寄存器
        public static bool write(string reigsterName, short value)
        {
            bool ret = false;
            bool isExisted = false;
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                foreach (var plc in PLCs)
                {
                   
                    if (plc.Value.Para.MemoryList.Exists(it => it.Name == reigsterName))
                    {
                        isExisted = true;
                        lock (PLC_lock)
                        {
                            plc.Value.values[reigsterName][0] = value;
                            ret = plc.Value.Write(reigsterName, value);
                            stopwatch.Stop();
                            if (ret == false)
                                LogHelper.Error($"寄存器名称为{reigsterName},写入失败,耗时:{(int)stopwatch.Elapsed.TotalMilliseconds}ms");
                            break;
                        }
                    }
                }
                stopwatch.Stop();
                if (isExisted == false)
                    LogHelper.Error($"寄存器名称为{reigsterName},没找到对应寄存器,耗时:{(int)stopwatch.Elapsed.TotalMilliseconds}ms");
            }
            catch (Exception e)
            {
                LogHelper.Error($"寄存器名称为{reigsterName},写入失败",e);
                ret = false;
            }
            return ret;
        }

        public static bool readValues(string plcName, out Dictionary<string, List<short>> values)
        {
            lock (PLC_lock)
            {
                values = PLCManager.Get<PLCBase>(plcName).getValues();
            }
            return PLCManager.Get<PLCBase>(plcName).result;

        }

        public static bool regNameToReg(string plcName,string regName, out string reg)
        {
            lock (PLC_lock)
            {
                if (PLCManager.Get<PLCBase>(plcName).Para.MemoryList.Exists(it => it.Name == regName))
                {
                    reg = PLCManager.Get<PLCBase>(plcName).Para.MemoryList.Where(it => it.Name == regName).Select(it => it.Address).First();
                    return true;
                }
                reg = "";
            }
            return false;
        }

        //读取寄存器
        public static bool read(string reigsterName,out short value)
        {
            bool ret = false;
            value = -1;
            try { 
            lock (PLC_lock)
                {
                

                foreach (var plc in PLCs)
                {
                    if (plc.Value.Para.MemoryList.Exists(it => it.Name == reigsterName))
                    {
                        value = plc.Value.values[reigsterName][0];
                        ret = plc.Value.result;
                        break;
                    }
                }
                }
            }
            catch (Exception e)
            {
                ret = false;                
            }
            return ret;
            
        }

        public static bool read(string reigsterName, out short[] value)
        {
            bool ret = false;
            value = null;
            try
            {
                lock (PLC_lock)
                {
                    

                    foreach (var plc in PLCs)
                    {
                        bool exist = plc.Value.Para.MemoryList.Exists(it => it.Name == reigsterName);
                        if (exist)
                        {
                            value = plc.Value.values[reigsterName].ToArray();
                            ret = plc.Value.result;
                            break;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ret = false;
            }
            return ret;

            
        }
    }
}
