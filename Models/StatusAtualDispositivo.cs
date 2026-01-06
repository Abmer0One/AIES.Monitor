using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AIES.Monitor.Models
{
    [Table("StatusAtualDispositivo")]
    public class StatusAtualDispositivo
    {
        [Key, ForeignKey("Dispositivo")]
        public int DispositivoId { get; set; }
        
        public virtual Dispositivo Dispositivo { get; set; }
        
        public int StatusAtual { get; set; } // 0=OK, 1=Falha, 2=Avariado
        
        public DateTime UltimaMudancaStatus { get; set; }
        
        public int? TempoRespostaAtual { get; set; }
        
        public DateTime DataAtualizacao { get; set; } = DateTime.Now;
    }
}