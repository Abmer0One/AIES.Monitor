using System;
using System.Windows.Controls;
using System.Windows.Data;
using AIES.Monitor.ViewModels;

namespace AIES.Monitor
{
    public partial class TempoOfflineView : UserControl
    {
        private readonly TempoOfflineViewModel _viewModel;

        public TempoOfflineView(TempoOfflineViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;
            
            // Atribuir a fonte de dados após InitializeComponent ter sido chamado
            if (FindName("TempoOfflineDataGrid") is DataGrid dataGrid)
            {
                dataGrid.ItemsSource = _viewModel.TempoOfflineList;
            }
        }

        public async void RefreshData()
        {
            await _viewModel.LoadTempoOfflineDataAsync();
        }
    }
}