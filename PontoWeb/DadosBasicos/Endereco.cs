namespace PontoWeb.DadosBasicos
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    public class Endereco
    {
        public Endereco(int Id)
        {
           new Endereco(Id)
            {
                Id = Id,
                Bairro = "",
                Numero = "0",
                Pais = "",
                Estado = "",
                Cep = "",
                EnderecoCompleto = "",
                Complemento = "",
                Cidade = "",
            };
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id {  get; set; }
        public string? EnderecoCompleto { get; set; }
        public string? Numero { get; set; }
        public string? Complemento { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public string? Cep { get; set; }
        public string Pais { get; set; } = "Brasil";
    }
}
