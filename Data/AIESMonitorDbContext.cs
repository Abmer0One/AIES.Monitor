using Microsoft.EntityFrameworkCore;
using AIES.Monitor.Models;

namespace AIES.Monitor.Data
{
    public class AIESMonitorDbContext : DbContext
    {
        public DbSet<Dispositivo> Dispositivos { get; set; }
        public DbSet<LogMonitoramento> LogsMonitoramento { get; set; }
        public DbSet<TempoOffline> TempoOffline { get; set; }
        public DbSet<StatusAtualDispositivo> StatusAtualDispositivos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Substitua pela sua string de conexão real
            optionsBuilder.UseSqlServer("Server=DESKTOP-TRTV175\\ABDSERVER;Database=AIESMonitorDB;Trusted_Connection=true;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuração para StatusAtualDispositivo com chave primária correta
            modelBuilder.Entity<StatusAtualDispositivo>()
                .HasKey(s => s.DispositivoId);

            // Outras configurações de modelo
            modelBuilder.Entity<Dispositivo>()
                .HasIndex(d => d.EnderecoIP);

            modelBuilder.Entity<LogMonitoramento>()
                .HasIndex(l => new { l.DispositivoId, l.DataVerificacao });

            modelBuilder.Entity<TempoOffline>()
                .HasIndex(t => new { t.DispositivoId, t.DataInicio });
        }
    }
}