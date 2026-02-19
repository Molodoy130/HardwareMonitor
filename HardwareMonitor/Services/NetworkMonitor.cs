using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HardwareMonitor.Models;
using System.Management;

namespace HardwareMonitor.Services
{
    public class NetworkMonitor
    {
        public List<NetworkInfo> GetNetworkAdapters()
        {
            var list = new List<NetworkInfo>();

            try
            {
                using (var searcher =
                    new ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapter WHERE MACAddress IS NOT NULL"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        list.Add(new NetworkInfo
                        {
                            Name = obj["Name"]?.ToString(),
                            MACAddress = obj["MACAddress"]?.ToString(),
                            Speed = obj["Speed"]?.ToString()
                        });
                    }
                }
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show("Ошибка сети: " + ex.Message);
            }

            return list;
        }
    }
}
