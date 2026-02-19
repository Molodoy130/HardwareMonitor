using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HardwareMonitor.Models;
using System.Management;

namespace HardwareMonitor.Services
{
    public class MemoryMonitor
    {
        public MemoryInfo GetMemoryInfo()
        {
            var memory = new MemoryInfo();

            using (var searcher = new ManagementObjectSearcher(
                "SELECT TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem"))
            {
                foreach (ManagementObject obj in searcher.Get())
                {
                    long totalKb = Convert.ToInt64(obj["TotalVisibleMemorySize"] ?? 0);
                    long freeKb = Convert.ToInt64(obj["FreePhysicalMemory"] ?? 0);

                    memory.TotalMemoryBytes = totalKb * 1024;
                    memory.AvailableMemoryBytes = freeKb * 1024;

                    memory.UsagePercentage =
                        100.0 * (memory.TotalMemoryBytes - memory.AvailableMemoryBytes)
                        / memory.TotalMemoryBytes;
                }
            }

            return memory;
        }
    }
}
