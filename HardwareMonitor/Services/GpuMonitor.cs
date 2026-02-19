using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HardwareMonitor.Models;
using System.Management;

namespace HardwareMonitor.Services
{
    public class GpuMonitor
    {
        public GpuInfo GetGpuInfo()
        {
            try
            {
                using (var searcher =
                    new ManagementObjectSearcher("SELECT * FROM Win32_VideoController"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        return new GpuInfo
                        {
                            Name = obj["Name"]?.ToString(),
                            DriverVersion = obj["DriverVersion"]?.ToString(),
                            VideoProcessor = obj["VideoProcessor"]?.ToString(),
                            AdapterRamBytes = Convert.ToInt64(obj["AdapterRAM"] ?? 0)
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Ошибка GPU: " + ex.Message);
            }

            return new GpuInfo();
        }
    }
}
