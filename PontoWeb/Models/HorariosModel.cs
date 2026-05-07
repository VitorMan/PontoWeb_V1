using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
namespace PontoWeb.Models
{
    public class HorariosModel
    {
        public enum DiasSemana
        {
            segunda,
            terca,
            quarta,
            quinta,
            sexta,
            sabado,
            domingo
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [StringLength(50)]
        [DisplayName("Descrição")]
        [Required(ErrorMessage="Descrição é obrigatória")]
        public string? Descricao{ get; set; } // Ex: "Horário Comercial"
        public string? Numero { get; set; }
        public DiasSemana DiaDaSemana { get; set; }
        [Required]
        [AllowNull]
        public TimeSpan? Entrada1 { get; set; }
        [Required]
        [AllowNull]
        public TimeSpan? Saida1 { get; set; }
        [AllowNull]
        public TimeSpan? Entrada2 { get; set; }
        [AllowNull]
        public TimeSpan? Saida2 { get; set; }
        [AllowNull]
        public TimeSpan? Entrada3 {  get; set; }
        [AllowNull]
        public TimeSpan? Saida3 {  get; set; }
        [AllowNull]
        public TimeSpan? Entrada4 { get; set;  }
        [AllowNull]
        public TimeSpan? Saida4 { get; set; }
        [AllowNull]
        public TimeSpan? Entrada5 { get; set; }
        [AllowNull]
        public TimeSpan? Saida5 { get; set; }
        ///////
        public int ToleranciaExtraMinutos { get; set; } = 5;
        public int ToleranciaFaltaMinutos { get; set; } = 5;
        public bool Compensado { get; set; } = false;
        public bool AlmocoLivre { get; set; } = false;
        public bool Folga { get; set; } = false;
        public bool Neutro { get; set; } = false;
        public bool Ativo { get; set; } = true;
    }
}
