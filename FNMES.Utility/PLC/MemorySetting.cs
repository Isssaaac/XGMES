using Org.BouncyCastle.Asn1.Mozilla;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace FNMES.Utility.PLC
{
    [Serializable]
    internal class MemorySetting:ICloneable
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public RegisterType RegisterType { get; set; }
        public int Length { get; set; }
        public string Description { get; set; }

        public MemorySetting(string name, string address, RegisterType registerType, int length, string description)
        {
            Name = name;
            Address = address;
            RegisterType = registerType;
            Length = length;
            Description = description;
        }
        public object Clone()
        {
            BinaryFormatter bf = new BinaryFormatter();
            MemoryStream ms = new MemoryStream();
            bf.Serialize(ms, this);
            ms.Position = 0;
            return (bf.Deserialize(ms));
        }
    }
}
