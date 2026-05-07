using PontoWeb.DadosBasicos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PontoWeb.ViewModels
{
    public class EmpresasCreateEditVM
    {
        public EmpresasDadosCreateEditVM Empresa { get; set; } = new();
        

    }
    public class EmpresasDadosCreateEditVM
    {
        
        public int Id { get; set; }
        //
        public string? NomeFantasia { get; set; }
        //
        public string? Cnpj { get; set; }
        public string? Cpf { get; set; }
        //
        public string? Incricao { get; set; } = "Isento";
        //
        public string? Telefone { get; set; }
        //
        public string? Email { get; set; }
        //
        public Endereco? EnderecoEmpresa { get; set; }
        //
        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
        //
        public bool Ativo { get; set; } = true;
        public string? Responsavel { get; set; }
        public string? CargoResponsavel { get; set; }
        //
        public string? EmailResponsavel { get; set; }
        public string? NFolhaEmpresa { get; set; }
    }
}
