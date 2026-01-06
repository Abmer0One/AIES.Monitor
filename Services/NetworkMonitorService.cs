using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AIES.Monitor.Models;
using AIES.Monitor.Services;
using AIES.Monitor.Data;
using Microsoft.EntityFrameworkCore;

namespace AIES.Monitor.Services
{
    public class NetworkMonitorService
    {
        private readonly PingService _pingService;
        private readonly DataService _dataService;
        private Timer _timer;
        private bool _isMonitoring;
        private int _intervalSeconds;

        public ObservableCollection<NetworkDevice> Devices { get; private set; }
        public int OnlineCount => Devices.Count(d => d.Status == DeviceStatus.OK);
        public int OfflineCount => Devices.Count(d => d.Status == DeviceStatus.Failure || d.Status == DeviceStatus.Malfunction);

        public event Action StatusCountsChanged;
        public event Action DevicesUpdated;

        public NetworkMonitorService(PingService pingService, DataService dataService)
        {
            _pingService = pingService;
            _dataService = dataService;
            Devices = new ObservableCollection<NetworkDevice>();
            _intervalSeconds = 10; // 10 segundos por padrão
        }

        public void SetMonitoringInterval(int seconds)
        {
            _intervalSeconds = seconds;
            if (_isMonitoring)
            {
                StartMonitoring();
            }
        }

        public void AddDevice(NetworkDevice device)
        {
            Devices.Add(device);
            UpdateStatusCounts();
        }

        public void AddDevices(params NetworkDevice[] devices)
        {
            foreach (var device in devices)
            {
                Devices.Add(device);
            }
            UpdateStatusCounts();
        }

        public async Task LoadDispositivosFromDatabaseAsync()
        {
            var dispositivosDb = await _dataService.GetAllDispositivosAsync();
            
            // Limpar dispositivos atuais
            Devices.Clear();
            
            // Converter dispositivos do banco para NetworkDevice e adicionar
            foreach (var dispDb in dispositivosDb)
            {
                var networkDevice = new NetworkDevice
                {
                    Number = dispDb.Numero,
                    Substation = dispDb.Subestacao,
                    DeviceName = dispDb.NomeDispositivo,
                    IpAddress = dispDb.EnderecoIP
                };
                
                // Carregar status atual do dispositivo
                var statusAtual = await _dataService.GetStatusAtualDispositivoAsync(dispDb.DispositivoId);
                if (statusAtual != null)
                {
                    networkDevice.Status = (DeviceStatus)statusAtual.StatusAtual;
                    networkDevice.ResponseTime = statusAtual.TempoRespostaAtual ?? 0;
                    networkDevice.LastChecked = statusAtual.UltimaMudancaStatus;
                }
                else
                {
                    networkDevice.Status = DeviceStatus.Failure; // Status padrão
                }
                
                Devices.Add(networkDevice);
            }
            
            UpdateStatusCounts();
        }

        public void StartMonitoring()
        {
            StopMonitoring();
            _isMonitoring = true;
            
            // Usar um timer com o intervalo configurado
            _timer = new Timer(async (_) => await MonitorDevicesAsync(), null, 
                TimeSpan.Zero, TimeSpan.FromSeconds(_intervalSeconds));
        }

        public void StopMonitoring()
        {
            _isMonitoring = false;
            _timer?.Dispose();
            _timer = null;
        }

        private async Task MonitorDevicesAsync()
        {
            if (!_isMonitoring) return;

            // Monitorar cada dispositivo em paralelo para melhor desempenho
            var tasks = Devices.Select(async device =>
            {
                if (device.Status != DeviceStatus.Malfunction) // Não pingar dispositivos marcados como avariados
                {
                    var (success, responseTime) = await _pingService.PingAsync(device.IpAddress);
                    
                    var newStatus = success ? DeviceStatus.OK : DeviceStatus.Failure;
                    var oldStatus = device.Status;
                    
                    device.Status = newStatus;
                    device.ResponseTime = responseTime;
                    device.LastChecked = DateTime.Now;
                    
                    // Registrar log no banco de dados
                    await RegisterLogToDatabase(device, newStatus, oldStatus, responseTime);
                }
            }).ToArray();

            await Task.WhenAll(tasks);
            
            UpdateStatusCounts();
            DevicesUpdated?.Invoke();
        }
        
        private string GetStatusDescriptionFromEnum(DeviceStatus status)
        {
            return status switch
            {
                DeviceStatus.OK => "Conectado",
                DeviceStatus.Failure => "Falha na Conexão",
                DeviceStatus.Malfunction => "Avariado/Não Pinga",
                _ => "Desconhecido"
            };
        }
        
        private async Task RegisterLogToDatabase(NetworkDevice device, DeviceStatus newStatus, DeviceStatus oldStatus, int responseTime)
        {
            // Criar um novo contexto para esta operação para evitar problemas de concorrência
            using var context = new AIESMonitorDbContext();
            var dataService = new DataService(context);
            
            // Encontrar o dispositivo correspondente no banco de dados
            var dispositivoDb = await dataService.GetAllDispositivosAsync();
            var dispositivo = dispositivoDb.FirstOrDefault(d => d.Numero == device.Number && d.EnderecoIP == device.IpAddress);
            
            if (dispositivo != null)
            {
                // Registrar log de monitoramento
                var log = new LogMonitoramento
                {
                    DispositivoId = dispositivo.DispositivoId,
                    Status = (int)newStatus,
                    TempoResposta = responseTime,
                    DataVerificacao = DateTime.Now,
                    DescricaoStatus = GetStatusDescriptionFromEnum(newStatus)
                };
                await dataService.AddLogMonitoramentoAsync(log);
                
                // Atualizar status atual do dispositivo
                var statusAtual = new StatusAtualDispositivo
                {
                    DispositivoId = dispositivo.DispositivoId,
                    StatusAtual = (int)newStatus,
                    UltimaMudancaStatus = DateTime.Now,
                    TempoRespostaAtual = responseTime
                };
                await dataService.UpdateStatusAtualDispositivoAsync(statusAtual);
                
                // Gerenciar tempo offline se necessário
                if (oldStatus == DeviceStatus.OK && newStatus != DeviceStatus.OK)
                {
                    // Dispositivo entrou em falha - iniciar registro de tempo offline
                    var tempoOffline = new TempoOffline
                    {
                        DispositivoId = dispositivo.DispositivoId,
                        DataInicio = DateTime.Now,
                        Motivo = "Falha na conectividade"
                    };
                    await dataService.AddTempoOfflineAsync(tempoOffline);
                }
                else if (oldStatus != DeviceStatus.OK && newStatus == DeviceStatus.OK)
                {
                    // Dispositivo recuperou - finalizar registro de tempo offline
                    var ultimoTempoOffline = await dataService.GetUltimoTempoOfflineAsync(dispositivo.DispositivoId);
                    if (ultimoTempoOffline != null && ultimoTempoOffline.DataFim == null)
                    {
                        ultimoTempoOffline.DataFim = DateTime.Now;
                        ultimoTempoOffline.DuracaoMinutos = (int)(ultimoTempoOffline.DataFim.Value - ultimoTempoOffline.DataInicio).TotalMinutes;
                        await dataService.UpdateTempoOfflineAsync(ultimoTempoOffline);
                    }
                }
            }
        }

        private void UpdateStatusCounts()
        {
            StatusCountsChanged?.Invoke();
        }

        public void SetDeviceStatus(int deviceNumber, DeviceStatus status)
        {
            var device = Devices.FirstOrDefault(d => d.Number == deviceNumber);
            if (device != null)
            {
                device.Status = status;
                device.LastChecked = DateTime.Now;
                UpdateStatusCounts();
                DevicesUpdated?.Invoke();
            }
        }

        public NetworkDevice[] GetDevicesBySubstation(string substation)
        {
            return Devices.Where(d => d.Substation.Equals(substation, StringComparison.OrdinalIgnoreCase)).ToArray();
        }

        public NetworkDevice[] GetDevicesByStatus(DeviceStatus status)
        {
            return Devices.Where(d => d.Status == status).ToArray();
        }
    }
}