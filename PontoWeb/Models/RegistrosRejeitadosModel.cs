namespace PontoWeb.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    
    public class RegistrosRejeitadosModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public int FuncionarioId { get; set; }

        [Required]
        public string? FuncionarioDocumento { get; set; }

        // Data e hora da batida
        [Required]
        public DateTime DataHora { get; set; }

        // Origem da batida

        // Número do equipamento
        public int? EquipamentoId { get; set; }

        // NSR (muito usado em REP)
        public int? Nsr { get; set; }

        // Batida ajustada manualmente

        // Observação

        // Relacionamento
        public required string Motivo {  get; set; }
    }
}
