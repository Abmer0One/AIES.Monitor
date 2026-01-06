using System;
using System.ComponentModel.DataAnnotations;

namespace AIES.Monitor.Models
{
    public class Dispositivo
    {
        [Key]
        public int DispositivoId { get; set; }
        
        public int Numero { get; set; }
        
        public string Subestacao { get; set; }
        
        public string NomeDispositivo { get; set; }
        
        public string EnderecoIP { get; set; }
        
        public bool Ativo { get; set; } = true;
        
        public DateTime DataCriacao { get; set; } = DateTime.Now;
        
        public DateTime DataModificacao { get; set; } = DateTime.Now;
    }
}