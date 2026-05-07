namespace PontoWeb.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    public class CalculosModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int FuncionarioId { get; set; }
        public DateOnly Data {  get; set; }
        public TimeSpan Extras { get; set; }
        public TimeSpan Faltas { get; set; }
        public TimeSpan Normais { get; set; }
        public TimeSpan Carga { get; set; }
        public TimeSpan Noturno { get; set; }
        public TimeSpan Ajuste { get; set; }


    }
}
