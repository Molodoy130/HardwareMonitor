using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Management;
using HardwareMonitor.Models;


namespace HardwareMonitor.Services
{
    public class CpuMonitor
    {
        public CpuInfo GetCpuInfo()
        {
            var cpuInfo = new CpuInfo();

            string query = "SELECT Name, NumberOfCores, NumberOfLogicalProcessors, " +
                           "MaxClockSpeed, Manufacturer, Architecture FROM Win32_Processor";

            try
            {
                using (var searcher = new ManagementObjectSearcher(query))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        cpuInfo.Name = obj["Name"]?.ToString();
                        cpuInfo.CoreCount = Convert.ToInt32(obj["NumberOfCores"] ?? 0);
                        cpuInfo.ThreadCount = Convert.ToInt32(obj["NumberOfLogicalProcessors"] ?? 0);
                        cpuInfo.BaseFrequency = Convert.ToInt32(obj["MaxClockSpeed"] ?? 0);
                        cpuInfo.Manufacturer = obj["Manufacturer"]?.ToString();

                        int arch = Convert.ToInt32(obj["Architecture"] ?? 0);
                        cpuInfo.Architecture = arch == 9 ? "x64" : "x86";

                        break;
                    }
                }

                cpuInfo.LoadPercentage = GetCpuLoad();
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка получения данных CPU: " + ex.Message);
            }

            return cpuInfo;
        }

        private double GetCpuLoad()
        {
            using (var searcher = new ManagementObjectSearcher(
                "SELECT PercentProcessorTime FROM Win32_PerfFormattedData_PerfOS_Processor WHERE Name='_Total'"))
            {
                foreach (ManagementObject obj in searcher.Get())
                {
                    return Convert.ToDouble(obj["PercentProcessorTime"] ?? 0);
                }
            }

            return 0;
        }
    }
}
