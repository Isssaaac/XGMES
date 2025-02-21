using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FNMES.Utility.PLC
{
    public abstract class PLCParaBase
    {
        public string Name { get; set; }
        public abstract bool IsAvailable { get; }
        private object _lock = new object();

        internal List<MemorySetting> MemoryList { get; private set; } = new List<MemorySetting>();

        public void AddMemory(string name, string address, RegisterType registerType, int length, string description)
        {
            lock (_lock)
            {
                if (MemoryList == null)
                {
                    MemoryList = new List<MemorySetting>();
                }
                for (int i = 0; i < MemoryList.Count; i++)
                {
                    if (MemoryList[i].Name == name)
                    {
                        MemoryList[i] = new MemorySetting(name, address, registerType, length, description);
                        return;
                    }
                }
                MemoryList.Add(new MemorySetting(name, address, registerType, length, description));
            }
        }

        public List<string> GetMemoryName()
        {
            lock (_lock)
            {
                return MemoryList.Select(mem => mem.Name).ToList(); 
            }
        }

        public void RemoveMemory(int index)
        {
            if (MemoryList != null && MemoryList.Count >= index)
            {
                MemoryList.Remove(MemoryList[index]);
            }
        }

        public void RemoveMemory(string memoryName)
        {
            foreach (var memory in MemoryList)
            {
                if (memory.Name == memoryName)
                {
                    MemoryList.Remove(memory);
                    break;
                }
            }
        }

        public void ClearMemory()
        {
            MemoryList.Clear();
        }

        internal bool IndexMemoryList(string name, out MemorySetting memory)
        {
            lock (_lock)
            {
                foreach (var member in MemoryList)
                {
                    if (member.Name == name && member.Address != "" && member.Address != null)
                    {
                        memory = (MemorySetting)member;//.Clone();
                        return true;
                    }
                }
                memory = null;
                return false;
            }
        }
    }
}
