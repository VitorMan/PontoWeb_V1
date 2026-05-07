namespace PontoWeb.ViewModels
{
    using PontoWeb.Models;
    public class BatidasVM
    {
        public List<BatidasDados> Batidas { get; set; } = new();

        public List<FuncionariosDados> Funcionarios { get; set; } = new();

    }
    public class BatidasDados
    {
        public int Id { get; set; }
        public int FuncionarioId{  get; set; }
        public DateOnly Dia { get; set; } 
        public TimeOnly Entrada1 { get; set; } 
        public TimeOnly Saida1 { get; set; } 
        public TimeOnly Entrada2 { get; set; } 
        public TimeOnly Saida2 { get; set; } 
        public TimeOnly Entrada3 { get; set; } 
        public TimeOnly Saida3 { get; set; } 
        public TimeOnly Entrada4 { get; set; } 
        public TimeOnly Saida4 { get; set; } 
        public TimeOnly Entrada5 { get; set; } 
        public TimeOnly Saida5 { get; set; } 
    }
    public class FuncionariosDados
    {
        public int Id { get; set; }
        public string? Nome { get; set; }

        public int? FuncionarioId {  get; set; }

        public string? Matricula { get; set; }

    }
}
