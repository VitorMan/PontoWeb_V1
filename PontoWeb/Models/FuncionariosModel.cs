using PontoWeb.DadosBasicos;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PontoWeb.Models
{
    public class FuncionariosModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        ///
        [StringLength(150)]
        public string? Nome { get; set; }
        [StringLength(14)]
        public string? Cpf { get; set; }
        public string? Pis { get; set; }
        /// 
        public DateTime DataAdmissao { get; set; }
        public DateTime DataDemissao { get; set; }
        ///
        public string? Matricula { get; set; }
        public string? Email { get; set; }
        public bool Ativo { get; set; } = true;
        ///
        public int CargoId { get; set; }
        public int DepartamentoId { get; set; }
        public int EmpresaId { get; set; }
        public int HorarioId {  get; set; }

        ///Classes Base
        public Endereco? Endereco { get; set; }


        //Dados Adicionais
        public DateTime DataNascimento { get; set; }
        //public int? EnderecoId { get; set; }

        ///
        //Chaves Estrangeiras
        public EmpresasModel? Empresa { get; set; }
        public CargoModel? Cargo { get; set; }
        public DepartamentoModel? Departamento { get; set; }
        public HorariosModel? Horario { get; set; }
    }
}
