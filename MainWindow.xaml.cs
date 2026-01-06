using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using AIES.Monitor.Models;
using AIES.Monitor.Services;
using AIES.Monitor.Data;
using AIES.Monitor.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AIES.Monitor;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private NetworkMonitorService _monitorService;
    private PingService _pingService;
    private DataService _dataService;
    private AIESMonitorDbContext _dbContext;
    private ObservableCollection<NetworkDevice> _filteredDevices;
    private bool _isEditing = false;
    private int _editingDeviceId = -1;
    private TempoOfflineViewModel _tempoOfflineViewModel;
    private TempoOfflineView _tempoOfflineViewControl;
    
    public MainWindow()
    {
        InitializeComponent();
        InitializeServices();
        LoadInitialDevices();
        SetupEventHandlers();
        PopulateSubstationFilter();
        UpdateStatusCounts(); // Chamar após carregar dispositivos
        
        // Carregar dados de tempo offline
        LoadTempoOfflineData();
        
        // Adicionar a view de tempo offline ao content presenter
        if (FindName("TempoOfflineContent") is ContentPresenter contentPresenter)
        {
            contentPresenter.Content = _tempoOfflineViewControl;
        }
    }
    
    private void InitializeServices()
    {
        _dbContext = new AIESMonitorDbContext();
        _dataService = new DataService(_dbContext);
        _pingService = new PingService();
        _monitorService = new NetworkMonitorService(_pingService, _dataService);
        _tempoOfflineViewModel = new TempoOfflineViewModel(new DataService(new AIESMonitorDbContext()));
        _filteredDevices = new ObservableCollection<NetworkDevice>();
        
        // Inicializar a aba de tempo offline
        _tempoOfflineViewControl = new TempoOfflineView(_tempoOfflineViewModel);
        
        // Atribuir a fonte de dados após InitializeComponent ter sido chamado
        if (FindName("DevicesDataGrid") is DataGrid devicesDataGrid)
        {
            devicesDataGrid.ItemsSource = _filteredDevices;
        }
    }
    
    private async void LoadInitialDevices()
    {
        await _monitorService.LoadDispositivosFromDatabaseAsync();
        ApplyFilters(); // Aplicar filtros iniciais
    }
    
    private void SetupEventHandlers()
    {
        _monitorService.StatusCountsChanged += OnStatusCountsChanged;
        _monitorService.DevicesUpdated += OnDevicesUpdated;
    }
    
    private void StartMonitorButton_Click(object sender, RoutedEventArgs e)
    {
        var selectedInterval = (ComboBoxItem)IntervalComboBox.SelectedItem;
        if (int.TryParse(selectedInterval?.Tag?.ToString(), out int intervalSeconds))
        {
            _monitorService.SetMonitoringInterval(intervalSeconds);
        }
        
        _monitorService.StartMonitoring();
    }
    
    private void StopMonitorButton_Click(object sender, RoutedEventArgs e)
    {
        _monitorService.StopMonitoring();
    }
    
    private void FilterSubstationComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }
    
    private void FilterStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }
    
    private void OnStatusCountsChanged()
    {
        // Atualizar contadores na UI (deve ser chamado na thread da UI)
        Dispatcher.Invoke(() =>
        {
            OnlineCountText.Text = $"Online: {_monitorService.OnlineCount}";
            OfflineCountText.Text = $"Offline: {_monitorService.OfflineCount}";
        });
    }
    
    private void OnDevicesUpdated()
    {
        // Atualizar a lista filtrada (deve ser chamado na thread da UI)
        Dispatcher.Invoke(() =>
        {
            ApplyFilters();
        });
    }
    
    private void ApplyFilters()
    {
        var filtered = _monitorService.Devices.AsEnumerable();
        
        // Filtrar por subestação se selecionada
        var selectedSubstation = FilterSubstationComboBox.SelectedItem as ComboBoxItem;
        if (selectedSubstation != null && selectedSubstation.Content.ToString() != "Todas as Subestações")
        {
            filtered = filtered.Where(d => d.Substation.Equals(selectedSubstation.Content.ToString(), StringComparison.OrdinalIgnoreCase));
        }
        
        // Filtrar por status se selecionado
        var selectedStatus = FilterStatusComboBox.SelectedItem as ComboBoxItem;
        if (selectedStatus != null)
        {
            if (selectedStatus.Content.ToString() == "OK")
            {
                filtered = filtered.Where(d => d.Status == DeviceStatus.OK);
            }
            else if (selectedStatus.Content.ToString() == "Falha")
            {
                filtered = filtered.Where(d => d.Status == DeviceStatus.Failure);
            }
            else if (selectedStatus.Content.ToString() == "Avariado")
            {
                filtered = filtered.Where(d => d.Status == DeviceStatus.Malfunction);
            }
        }
        
        // Atualizar a coleção filtrada
        _filteredDevices.Clear();
        foreach (var device in filtered.OrderBy(d => d.Number))
        {
            _filteredDevices.Add(device);
        }
    }
    
    private void PopulateSubstationFilter()
    {
        // Adicionar subestações únicas ao filtro
        var substations = _monitorService.Devices
            .Select(d => d.Substation)
            .Distinct()
            .OrderBy(s => s)
            .ToList();
            
        FilterSubstationComboBox.Items.Clear();
        FilterSubstationComboBox.Items.Add(new ComboBoxItem { Content = "Todas as Subestações" });
        
        foreach (var substation in substations)
        {
            FilterSubstationComboBox.Items.Add(new ComboBoxItem { Content = substation });
        }
        
        FilterSubstationComboBox.SelectedIndex = 0;
    }
    
    private void UpdateStatusCounts()
    {
        // Atualizar contadores na UI (deve ser chamado na thread da UI)
        Dispatcher.Invoke(() =>
        {
            OnlineCountText.Text = $"Online: {_monitorService.OnlineCount}";
            OfflineCountText.Text = $"Offline: {_monitorService.OfflineCount}";
        });
    }
    
    private async void AddDeviceButton_Click(object sender, RoutedEventArgs e)
    {
        var result = await ShowDeviceDialog(null);
        if (result != null)
        {
            var dispositivo = new Dispositivo
            {
                Numero = result.Number,
                Subestacao = result.Substation,
                NomeDispositivo = result.DeviceName,
                EnderecoIP = result.IpAddress,
                Ativo = true,
                DataCriacao = DateTime.Now,
                DataModificacao = DateTime.Now
            };
            
            await _dataService.AddDispositivoAsync(dispositivo);
            
            // Recarregar dispositivos do banco
            await _monitorService.LoadDispositivosFromDatabaseAsync();
            ApplyFilters();
            UpdateStatusCounts();
        }
    }
    
    private async void EditDeviceButton_Click(object sender, RoutedEventArgs e)
    {
        var selectedDevice = DevicesDataGrid.SelectedItem as NetworkDevice;
        if (selectedDevice == null)
        {
            MessageBox.Show("Por favor, selecione um dispositivo para editar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        
        var result = await ShowDeviceDialog(selectedDevice);
        if (result != null)
        {
            // Encontrar o dispositivo correspondente no banco de dados
            var dispositivoDb = await _dataService.GetDispositivoByNumeroAsync(selectedDevice.Number);
            if (dispositivoDb != null)
            {
                dispositivoDb.Numero = result.Number;
                dispositivoDb.Subestacao = result.Substation;
                dispositivoDb.NomeDispositivo = result.DeviceName;
                dispositivoDb.EnderecoIP = result.IpAddress;
                dispositivoDb.DataModificacao = DateTime.Now;
                
                await _dataService.UpdateDispositivoAsync(dispositivoDb);
                
                // Recarregar dispositivos do banco
                await _monitorService.LoadDispositivosFromDatabaseAsync();
                ApplyFilters();
                UpdateStatusCounts();
            }
        }
    }
    
    private async void DeleteDeviceButton_Click(object sender, RoutedEventArgs e)
    {
        var selectedDevice = DevicesDataGrid.SelectedItem as NetworkDevice;
        if (selectedDevice == null)
        {
            MessageBox.Show("Por favor, selecione um dispositivo para excluir.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        
        var result = MessageBox.Show(
            $"Tem certeza que deseja excluir o dispositivo {selectedDevice.DeviceName} (IP: {selectedDevice.IpAddress})?",
            "Confirmar Exclusão",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);
        
        if (result == MessageBoxResult.Yes)
        {
            // Encontrar o dispositivo correspondente no banco de dados
            var dispositivoDb = await _dataService.GetDispositivoByNumeroAsync(selectedDevice.Number);
            if (dispositivoDb != null)
            {
                dispositivoDb.Ativo = false; // Marcar como inativo em vez de excluir fisicamente
                dispositivoDb.DataModificacao = DateTime.Now;
                
                await _dataService.UpdateDispositivoAsync(dispositivoDb);
                
                // Recarregar dispositivos do banco
                await _monitorService.LoadDispositivosFromDatabaseAsync();
                ApplyFilters();
                UpdateStatusCounts();
            }
        }
    }
    
    private async Task<NetworkDevice> ShowDeviceDialog(NetworkDevice device)
    {
        var dialog = new DeviceDialog(device);
        var result = dialog.ShowDialog();
        
        if (result == true)
        {
            return dialog.Device;
        }
        
        return null;
    }
    
    private async void LoadTempoOfflineData()
    {
        await _tempoOfflineViewModel.LoadTempoOfflineDataAsync();
    }
    
    private async void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Atualizar dados de tempo offline quando a aba for selecionada
        if (e.Source is TabControl)
        {
            var tabControl = sender as TabControl;
            if (tabControl.SelectedItem is TabItem tabItem && tabItem.Header.ToString() == "Tempo Offline")
            {
                await _tempoOfflineViewModel.LoadTempoOfflineDataAsync();
            }
        }
    }
    
    protected override void OnClosed(EventArgs e)
    {
        _monitorService.StopMonitoring();
        _dbContext?.Dispose();
        base.OnClosed(e);
    }
}