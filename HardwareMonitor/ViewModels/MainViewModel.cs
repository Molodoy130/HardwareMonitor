using HardwareMonitor.Models;
using HardwareMonitor.Services;
using HardwareMonitor.Utils;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace HardwareMonitor.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        #region Services

        private readonly CpuMonitor _cpuMonitor = new CpuMonitor();
        private readonly MemoryMonitor _memoryMonitor = new MemoryMonitor();
        private readonly DiskMonitor _diskMonitor = new DiskMonitor();
        private readonly GpuMonitor _gpuMonitor = new GpuMonitor();
        private readonly NetworkMonitor _networkMonitor = new NetworkMonitor();
        private readonly ExportService _exportService = new ExportService();

        #endregion

        private readonly DispatcherTimer _timer;

        #region Commands

        public ICommand RefreshCommand { get; }
        public ICommand ExportTxtCommand { get; }
        public ICommand ExportCsvCommand { get; }
        public ICommand ExportJsonCommand { get; }

        #endregion

        #region Properties

        private CpuInfo _cpuInfo;
        public CpuInfo CpuInfo
        {
            get => _cpuInfo;
            set => SetProperty(ref _cpuInfo, value);
        }

        private MemoryInfo _memoryInfo;
        public MemoryInfo MemoryInfo
        {
            get => _memoryInfo;
            set => SetProperty(ref _memoryInfo, value);
        }

        private List<LogicalDiskInfo> _disks;
        public List<LogicalDiskInfo> Disks
        {
            get => _disks;
            set => SetProperty(ref _disks, value);
        }

        private GpuInfo _gpuInfo;
        public GpuInfo GpuInfo
        {
            get => _gpuInfo;
            set => SetProperty(ref _gpuInfo, value);
        }

        private List<NetworkInfo> _networkAdapters;
        public List<NetworkInfo> NetworkAdapters
        {
            get => _networkAdapters;
            set => SetProperty(ref _networkAdapters, value);
        }

        public ObservableCollection<double> CpuHistory { get; }
            = new ObservableCollection<double>();
        public ObservableCollection<double> MemoryHistory { get; }
             = new ObservableCollection<double>();

        public ObservableCollection<double> DiskHistory { get; }
            = new ObservableCollection<double>();

        public ObservableCollection<double> GpuHistory { get; }
            = new ObservableCollection<double>();

        public ObservableCollection<double> NetworkHistory { get; }
            = new ObservableCollection<double>();


        private bool _isUpdating;
        public bool IsUpdating
        {
            get => _isUpdating;
            set => SetProperty(ref _isUpdating, value);
        }

        #endregion

        public MainViewModel()
        {
            RefreshCommand = new RelayCommand(async () => await RefreshDataAsync());
            ExportTxtCommand = new RelayCommand(ExportToTxt);
            ExportCsvCommand = new RelayCommand(ExportToCsv);
            ExportJsonCommand = new RelayCommand(ExportToJson);

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(3)
            };

            _timer.Tick += async (s, e) => await RefreshDataAsync();
            _timer.Start();

            _ = RefreshDataAsync();
        }

        #region Refresh

        private async Task RefreshDataAsync()
        {
            if (IsUpdating)
                return;

            try
            {
                IsUpdating = true;

                // Получаем данные в фоне
                var cpuTask = Task.Run(() => _cpuMonitor.GetCpuInfo());
                var memoryTask = Task.Run(() => _memoryMonitor.GetMemoryInfo());
                var diskTask = Task.Run(() => _diskMonitor.GetLogicalDisks());
                var gpuTask = Task.Run(() => _gpuMonitor.GetGpuInfo());
                var netTask = Task.Run(() => _networkMonitor.GetNetworkAdapters());

                await Task.WhenAll(cpuTask, memoryTask, diskTask, gpuTask, netTask);

                // Обновляем UI в главном потоке
                CpuInfo = cpuTask.Result;
                MemoryInfo = memoryTask.Result;
                Disks = diskTask.Result;
                GpuInfo = gpuTask.Result;
                NetworkAdapters = netTask.Result;

                UpdateCpuHistory(CpuInfo?.LoadPercentage ?? 0);
                UpdateHistory(CpuHistory, CpuInfo?.LoadPercentage ?? 0);
                UpdateHistory(MemoryHistory, MemoryInfo?.UsagePercentage ?? 0);

                // Средняя загрузка дисков
                double diskLoad = 0;
                if (Disks != null && Disks.Count > 0)
                {
                    double sum = 0;
                    foreach (var d in Disks)
                        sum += d.UsagePercentage;

                    diskLoad = sum / Disks.Count;
                }
                UpdateHistory(DiskHistory, diskLoad);

                // GPU (можно использовать RAM как показатель)
                UpdateHistory(GpuHistory, GpuInfo?.AdapterRamGB ?? 0);

                // Сеть (если есть адаптеры — считаем их количество как активность)
                double netLoad = NetworkAdapters?.Count ?? 0;
                UpdateHistory(NetworkHistory, netLoad);

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка обновления данных:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                IsUpdating = false;
            }
        }

        private void UpdateCpuHistory(double value)
        {
            if (CpuHistory.Count > 40)
                CpuHistory.RemoveAt(0);

            CpuHistory.Add(value);
        }
        private void UpdateHistory(ObservableCollection<double> collection, double value)
        {
            if (collection.Count > 40)
                collection.RemoveAt(0);

            collection.Add(value);
        }


        #endregion

        #region Export

        private void ExportToTxt()
        {
            var dialog = new SaveFileDialog { Filter = "Text files (*.txt)|*.txt" };
            if (dialog.ShowDialog() != true) return;

            var sb = new StringBuilder();

            sb.AppendLine("===== CPU =====");
            sb.AppendLine($"Name: {CpuInfo?.Name}");
            sb.AppendLine($"Load: {CpuInfo?.LoadPercentage:F1}%");

            sb.AppendLine("\n===== MEMORY =====");
            sb.AppendLine($"Total: {MemoryInfo?.TotalMemoryGB:F1} GB");
            sb.AppendLine($"Usage: {MemoryInfo?.UsagePercentage:F1}%");

            sb.AppendLine("\n===== GPU =====");
            sb.AppendLine($"Name: {GpuInfo?.Name}");
            sb.AppendLine($"RAM: {GpuInfo?.AdapterRamGB:F1} GB");

            sb.AppendLine($"\nExport Date: {DateTime.Now}");

            _exportService.ExportToTxt(dialog.FileName, sb.ToString());
        }

        private void ExportToJson()
        {
            var dialog = new SaveFileDialog { Filter = "JSON files (*.json)|*.json" };
            if (dialog.ShowDialog() != true) return;

            var exportData = new
            {
                CpuInfo,
                MemoryInfo,
                Disks,
                GpuInfo,
                NetworkAdapters,
                ExportDate = DateTime.Now
            };

            _exportService.ExportToJson(dialog.FileName, exportData);
        }

        private void ExportToCsv()
        {
            var dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv" };
            if (dialog.ShowDialog() != true) return;

            var sb = new StringBuilder();
            sb.AppendLine("CPU Load");
            sb.AppendLine($"{CpuInfo?.LoadPercentage:F1}");

            _exportService.ExportToCsv(dialog.FileName, sb.ToString());
        }

        #endregion
    }
}
