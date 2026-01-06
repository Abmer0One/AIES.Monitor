using AIES.Monitor.Data;
using AIES.Monitor.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AIES.Monitor.Services
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeDatabaseAsync(AIESMonitorDbContext context)
        {
            // Garantir que o banco de dados seja criado
            await context.Database.EnsureCreatedAsync();
            
            // Não adicionar dispositivos iniciais - usar apenas dados existentes no banco
        }
    }
}