using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HardwareMonitor.Models
{
    public class LogicalDiskInfo
    {
        public string DriveLetter { get; set; }

        public long TotalSizeBytes { get; set; }

        public long FreeSizeBytes { get; set; }

        public string FileSystem { get; set; }
        public double TotalSizeGB => TotalSizeBytes / 1024.0 / 1024 / 1024;
        public double FreeSizeGB => FreeSizeBytes / 1024.0 / 1024 / 1024;


        public double UsagePercentage
        {
            get
            {
                if (TotalSizeBytes == 0)
                    return 0;

                return 100.0 * (TotalSizeBytes - FreeSizeBytes) / TotalSizeBytes;
            }
        }
    }
}
