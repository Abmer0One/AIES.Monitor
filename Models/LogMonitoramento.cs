using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIES.Monitor.Models
{
    public class LogMonitoramento
    {
        [Key]
        public int LogId { get; set; }
        
        public int DispositivoId { get; set; }
        
        public virtual Dispositivo Dispositivo { get; set; }
        
        public int Status { get; set; } // 0=OK, 1=Falha, 2=Avariado
        
        public int? TempoResposta { get; set; }
        
        public DateTime DataVerificacao { get; set; }
        
        public string DescricaoStatus { get; set; }
        
        public DateTime DataRegistro { get; set; } = DateTime.Now;
    }
}