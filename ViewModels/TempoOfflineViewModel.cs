using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using AIES.Monitor.Models;
using AIES.Monitor.Services;

namespace AIES.Monitor.ViewModels
{
    public class TempoOfflineViewModel
    {
        public ObservableCollection<TempoOfflineDisplay> TempoOfflineList { get; set; }
        private readonly DataService _dataService;

        public TempoOfflineViewModel(DataService dataService)
        {
            _dataService = dataService;
            TempoOfflineList = new ObservableCollection<TempoOfflineDisplay>();
        }

        public async Task LoadTempoOfflineDataAsync()
        {
            try
            {
                var tempoOfflineData = await _dataService.GetAllTempoOfflineWithDispositivoInfoAsync();
                TempoOfflineList.Clear();
                
                foreach (var item in tempoOfflineData)
                {
                    TempoOfflineList.Add(item);
                }
            }
            catch (Exception ex)
            {
                // Em uma aplicação real, você pode querer usar um logger
                Console.WriteLine($"Erro ao carregar dados de tempo offline: {ex.Message}");
            }
        }
    }
}