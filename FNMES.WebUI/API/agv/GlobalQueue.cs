using FNMES.WebUI.API.agv;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace FNMES.WebUI.API.agv
{
    public static class GlobalQueue
    {
        //public static ConcurrentQueue<string> Queue = new ConcurrentQueue<string>();
        public static Queue<string> Queue = new Queue<string>();
    }
}
