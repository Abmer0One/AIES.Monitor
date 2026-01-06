using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIES.Monitor.Models
{
    public class TempoOffline
    {
        [Key]
        public int TempoOfflineId { get; set; }
        
        public int DispositivoId { get; set; }
        
        public virtual Dispositivo Dispositivo { get; set; }
        
        public DateTime DataInicio { get; set; }
        
        public DateTime? DataFim { get; set; }
        
        public int? DuracaoMinutos { get; set; }
        
        public string Motivo { get; set; }
        
        public DateTime DataRegistro { get; set; } = DateTime.Now;
    }
}