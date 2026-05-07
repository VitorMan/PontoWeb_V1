namespace PontoWeb.ViewModels
{
    using PontoWeb.Models;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    public class EmpresasIndexVM
    {
        public List<EmpresaIndexDadosVM> Empresas{ get; set; } = new();

        public int quantidade => Empresas.Count();

    } 
    
    public class EmpresaIndexDadosVM
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public string? CNPJ { get; set; }
        public string? CPF { get; set; }
        public string? NFolha { get; set; }
        public required string Situacao { get; set; }


    }
}
