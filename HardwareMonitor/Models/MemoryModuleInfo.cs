using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HardwareMonitor.Models
{
    public class MemoryModuleInfo
    {
        public string Manufacturer { get; set; }

        public string PartNumber { get; set; }

        public long CapacityBytes { get; set; }

        public int SpeedMHz { get; set; }

        public string SerialNumber { get; set; }
    }
}
