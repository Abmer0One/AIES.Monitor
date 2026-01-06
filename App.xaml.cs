using System.Configuration;
using System.Data;
using System.Windows;
using AIES.Monitor.Data;
using AIES.Monitor.Services;
using Microsoft.EntityFrameworkCore;

namespace AIES.Monitor;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        // Inicializar o banco de dados
        using (var context = new AIESMonitorDbContext())
        {
            await DatabaseInitializer.InitializeDatabaseAsync(context);
        }
        
        base.OnStartup(e);
    }
}

