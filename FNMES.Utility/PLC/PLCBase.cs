using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FNMES.Utility.PLC
{
    public abstract class PLCBase
    {
        
        //寄存器名称(非寄存器本身)和值
        public Dictionary<string, List<short>> values { get; set; } = new Dictionary<string, List<short>>();
        
        public abstract Dictionary<string, List<short>> getValues();

        //默认为false
        public bool result = false;
        public Task task { get; set; }

        public virtual PLCParaBase Para { get; set; }
        public abstract bool IsOpen { get; set; }
        public event EventHandler IsOpenChanged;

        public PLCBase() { }
        public bool initDone = false;
        public abstract bool Open();
        public abstract bool Close();
        public abstract void Update(string IP,int Port);

        #region 写入方法
        public abstract bool Write(string memoryName, short value);
        public abstract bool Write(string memoryName, short[] value);
        public abstract bool Write(string memoryName, int value);
        public abstract bool Write(string memoryName, int[] value);
        public abstract bool Write(string memoryName, float value);
        public abstract bool Write(string memoryName, float[] value);
        public abstract bool Write(string memoryName, double value);
        public abstract bool Write(string memoryName, double[] value);
        public abstract bool Write(string memoryName, string value);
        #endregion

        #region 读取方法
        public abstract bool Read(string memoryName,out short value);
        public abstract bool Read(string memoryName, out short[] value);
        public abstract bool Read(string memoryName, out int value);
        public abstract bool Read(string memoryName, out int[] value);
        public abstract bool Read(string memoryName, out float value);
        public abstract bool Read(string memoryName, out float[] value);
        public abstract bool Read(string memoryName, out double value);
        public abstract bool Read(string memoryName, out double[] value);
        public abstract bool Read(string memoryName, out string value);
        #endregion

        public virtual void Dispose()
        {
            if (IsOpen)
            {
                Close();
            }
            Dispose();
        }

        public override string ToString()
        {
            return Para.Name;
        }
        //执行连接后的任务
        public abstract void startTask();
        protected void OnIsOpenChanged()
        {
            IsOpenChanged?.Invoke(this, EventArgs.Empty);
        }

        protected bool CanConvertTo<ConvertType>(IConvertible value) where ConvertType : IConvertible
        {
            try
            {
                if (value == null)
                {
                    return false;
                }
                value.ToType(typeof(ConvertType), null);
                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}
