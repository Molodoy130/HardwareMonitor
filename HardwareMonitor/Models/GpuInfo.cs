using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HardwareMonitor.Models
{
    public class GpuInfo
    {
        public string Name { get; set; }
        public string DriverVersion { get; set; }
        public string VideoProcessor { get; set; }
        public long AdapterRamBytes { get; set; }
        public double AdapterRamGB => AdapterRamBytes / 1024.0 / 1024 / 1024;

    }
}

