namespace PontoWeb.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class RegistrosModel
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // Funcionário
        [Required]
        public int FuncionarioId { get; set; }


        [Required]
        public string? FuncionarioDocumento { get; set; }

        // Data e hora da batida
        [Required]
        public DateTime DataHora { get; set; }

        // Origem da batida
        public OrigemBatida Origem { get; set; }

        // Número do equipamento
        public int? EquipamentoId { get; set; }

        // NSR (muito usado em REP)
        public int? Nsr { get; set; }

        // Batida ajustada manualmente
        public bool Manual { get; set; } = false;

        // Observação
        [StringLength(200)]
        public string? Observacao { get; set; }

        // Relacionamento

        public enum OrigemBatida
        {
            Relogio,
            Web,
            Mobile,
            Importacao
        }

    }
}
