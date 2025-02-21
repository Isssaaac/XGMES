using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FNMES.Utility.PLC
{
    public class OmronFinsTCPPara:PLCParaBase
    {
        public string IP { get; set; }
        public int Port { get; set; }
        public short TimeOut { get; set; }
        public override bool IsAvailable
        {
            get {
                return IP != null && IP != "" && Port != 0 && TimeOut != 0;
            }
        }

        public OmronFinsTCPPara()
        {
            Name = "test";
            IP = "192.168.100.1";
            Port = 9600;
            TimeOut = 1000;
        }

        public OmronFinsTCPPara(string name, string IP, int Port, short TimeOut)
        {
            this.Name = name;
            this.IP = IP;
            this.Port = Port;
            this.TimeOut = TimeOut;
        }

        public static OmronFinsTCPPara DefaultParam()
        { 
            return new OmronFinsTCPPara();
        }
    }
}
