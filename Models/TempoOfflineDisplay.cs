using System;

namespace AIES.Monitor.Models
{
    public class TempoOfflineDisplay
    {
        public int TempoOfflineId { get; set; }
        public string NomeDispositivo { get; set; }
        public string EnderecoIP { get; set; }
        public string Subestacao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public int? DuracaoMinutos { get; set; }
        public string Motivo { get; set; }
        public DateTime DataRegistro { get; set; }
    }
}