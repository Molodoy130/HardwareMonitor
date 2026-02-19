using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HardwareMonitor.Models;
using System.Management;

namespace HardwareMonitor.Services
{
    public class DiskMonitor
    {
        public List<LogicalDiskInfo> GetLogicalDisks()
        {
            var disks = new List<LogicalDiskInfo>();

            using (var searcher = new ManagementObjectSearcher(
                "SELECT DeviceID, Size, FreeSpace, FileSystem FROM Win32_LogicalDisk WHERE DriveType=3"))
            {
                foreach (ManagementObject obj in searcher.Get())
                {
                    disks.Add(new LogicalDiskInfo
                    {
                        DriveLetter = obj["DeviceID"]?.ToString(),
                        TotalSizeBytes = Convert.ToInt64(obj["Size"] ?? 0),
                        FreeSizeBytes = Convert.ToInt64(obj["FreeSpace"] ?? 0),
                        FileSystem = obj["FileSystem"]?.ToString()
                    });
                }
            }

            return disks;
        }
    }
}
