using System;

namespace CTVAMIL_2.Models
{
    public class uspLogDML_Listar_Result
    {
        public long ProcessLogId { get; set; }
        public DateTime? DataProcessamento { get; set; }
        public string Nome { get; set; }
        public string AliasTabela { get; set; }
        public string CorTabela { get; set; }
        public string Usuario { get; set; }
        public int? QuantidadeValidados { get; set; }
        public int? QuantidadeErros { get; set; }
        public int? QtdeExcluido { get; set; }
        public int? QtdeAlterado { get; set; }
        public int? QtdeInserido { get; set; }
    }
}
