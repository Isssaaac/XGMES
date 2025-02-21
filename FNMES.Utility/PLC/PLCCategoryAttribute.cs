using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FNMES.Utility.PLC
{
    [AttributeUsage(AttributeTargets.Class)]
    internal class PLCCategoryAttribute : Attribute
    {
        public string Name { get; set; }
        public PLCCategoryAttribute(string name)
        {
            Name = name;
        }
    }
}
