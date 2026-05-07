namespace PontoWeb.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Diagnostics.CodeAnalysis;

    public class CartaoPontoModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int FuncionarioId { get; set; }
        [AllowNull]
        public DateOnly Data {  get; set; }
        [AllowNull]
        public TimeOnly Entrada1 { get; set; }
        [AllowNull]
        public TimeOnly Saida1 { get; set; }
        [AllowNull]
        public TimeOnly Entrada2 { get; set; }
        [AllowNull] 
        public TimeOnly Saida2 { get; set; }
        [AllowNull] 
        public TimeOnly Entrada3 { get; set; }
        [AllowNull] 
        public TimeOnly Saida3 { get; set; }
        [AllowNull] 
        public TimeOnly Entrada4 { get; set; }
        [AllowNull] 
        public TimeOnly Saida4 { get; set; }
        [AllowNull]
        public TimeOnly Entrada5 { get; set; }
        [AllowNull] 
        public TimeOnly Saida5 { get; set; } 
        ///Boleanos de forma de cálculos
        public bool Compensado { get; set; } = false;
        public bool AlmocoLivre { get; set; } = false;
        public bool Folga {  get; set; } = false;
        public bool Neutro { get; set; } = false;
        
    
    }
}
