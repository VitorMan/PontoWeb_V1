using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PontoWeb.DadosBasicos;
namespace PontoWeb.Models
{
    public class EmpresasModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        //
        [Required(ErrorMessage ="O campo NOME é obrigatório")]
        [StringLength(150)]
        [DisplayName("Nome Fantasia")]
        public string? NomeFantasia { get; set; }
        //
        [Required(ErrorMessage = "O campo CNPJ é obrigatório")]
        [StringLength(18)]
        public string? Cnpj { get; set; }
        [Required(ErrorMessage = "O campo CPF é obrigatório")]
        [StringLength(14)]
        public string? Cpf { get;set; }
        //
        [StringLength(14)]
        public string? Incricao { get; set; } = "Isento";

        [StringLength(20)]
        public string? Telefone { get; set; }

        [StringLength(150)]
        public string? Email { get; set; }

        public Endereco? EnderecoEmpresa { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

        public bool Ativo { get; set; } = true;
        [Required(ErrorMessage = "O campo RESPONSAVEL é obrigatório")]
        public string? Responsavel { get; set; }
        [Required(ErrorMessage = "O campo RESPONSAVEL CARGO é obrigatório")]
        public string? CargoResponsavel { get;set;  }

        [Required(ErrorMessage = "O campo RESPONSAVEL EMAIL é obrigatório")]
        public string? EmailResponsavel { get; set; }
        [DisplayName("N° Folha")]
        public string? NFolhaEmpresa { get; set; }

    }
}
