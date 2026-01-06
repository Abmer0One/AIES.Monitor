using AIES.Monitor.Data;
using AIES.Monitor.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIES.Monitor.Services
{
    public class DataService
    {
        private readonly AIESMonitorDbContext _context;

        public DataService(AIESMonitorDbContext context)
        {
            _context = context;
        }

        // Métodos para Dispositivos
        public async Task<List<Dispositivo>> GetAllDispositivosAsync()
        {
            return await _context.Dispositivos
                .Where(d => d.Ativo)
                .OrderBy(d => d.Numero)
                .ToListAsync();
        }

        public async Task<Dispositivo> GetDispositivoByIdAsync(int id)
        {
            return await _context.Dispositivos.FindAsync(id);
        }

        public async Task<Dispositivo> GetDispositivoByNumeroAsync(int numero)
        {
            return await _context.Dispositivos
                .FirstOrDefaultAsync(d => d.Numero == numero);
        }

        public async Task AddDispositivoAsync(Dispositivo dispositivo)
        {
            _ = _context.Dispositivos.Add(dispositivo);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateDispositivoAsync(Dispositivo dispositivo)
        {
            _context.Dispositivos.Update(dispositivo);
            await _context.SaveChangesAsync();
        }

        // Métodos para Logs de Monitoramento
        public async Task AddLogMonitoramentoAsync(LogMonitoramento log)
        {
            _ = _context.LogsMonitoramento.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<List<LogMonitoramento>> GetLogsByDispositivoAsync(int dispositivoId, int limit = 100)
        {
            return await _context.LogsMonitoramento
                .Where(l => l.DispositivoId == dispositivoId)
                .OrderByDescending(l => l.DataVerificacao)
                .Take(limit)
                .ToListAsync();
        }

        // Métodos para Tempo Offline
        public async Task AddTempoOfflineAsync(TempoOffline tempoOffline)
        {
            _ = _context.TempoOffline.Add(tempoOffline);
            await _context.SaveChangesAsync();
        }

        public async Task<TempoOffline> GetUltimoTempoOfflineAsync(int dispositivoId)
        {
            return await _context.TempoOffline
                .Where(t => t.DispositivoId == dispositivoId)
                .OrderByDescending(t => t.DataInicio)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateTempoOfflineAsync(TempoOffline tempoOffline)
        {
            _context.TempoOffline.Update(tempoOffline);
            await _context.SaveChangesAsync();
        }

        // Métodos para Status Atual do Dispositivo
        public async Task<StatusAtualDispositivo> GetStatusAtualDispositivoAsync(int dispositivoId)
        {
            return await _context.StatusAtualDispositivos
                .FirstOrDefaultAsync(s => s.DispositivoId == dispositivoId);
        }

        public async Task UpdateStatusAtualDispositivoAsync(StatusAtualDispositivo statusAtual)
        {
            var existing = await _context.StatusAtualDispositivos
                .FirstOrDefaultAsync(s => s.DispositivoId == statusAtual.DispositivoId);

            if (existing != null)
            {
                // Atualizar o registro existente
                existing.StatusAtual = statusAtual.StatusAtual;
                existing.UltimaMudancaStatus = statusAtual.UltimaMudancaStatus;
                existing.TempoRespostaAtual = statusAtual.TempoRespostaAtual;
                existing.DataAtualizacao = DateTime.Now;

                _ = _context.StatusAtualDispositivos.Update(existing);
            }
            else
            {
                // Criar novo registro
                statusAtual.DataAtualizacao = DateTime.Now;
                _ = _context.StatusAtualDispositivos.Add(statusAtual);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<StatusAtualDispositivo>> GetAllStatusAtuaisAsync()
        {
            return await _context.StatusAtualDispositivos
                .ToListAsync();
        }

        // Método para obter todos os registros de tempo offline com informações do dispositivo
        public async Task<List<TempoOfflineDisplay>> GetAllTempoOfflineWithDispositivoInfoAsync()
        {
            using var context = new AIESMonitorDbContext();
            return await context.TempoOffline
                .Include(t => t.Dispositivo)
                .Select(t => new TempoOfflineDisplay
                {
                    TempoOfflineId = t.TempoOfflineId,
                    NomeDispositivo = t.Dispositivo.NomeDispositivo,
                    EnderecoIP = t.Dispositivo.EnderecoIP,
                    Subestacao = t.Dispositivo.Subestacao,
                    DataInicio = t.DataInicio,
                    DataFim = t.DataFim,
                    DuracaoMinutos = t.DuracaoMinutos,
                    Motivo = t.Motivo,
                    DataRegistro = t.DataRegistro
                })
                .OrderByDescending(t => t.DataInicio)
                .ToListAsync();
        }
    }
}