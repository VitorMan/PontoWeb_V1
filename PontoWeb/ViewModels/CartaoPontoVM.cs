namespace PontoWeb.ViewModels
{
    public class CartaoPontoVM
    {
        public int FuncionarioId { get; set; }

        public DateOnly DataInicio { get; set; }
        public DateOnly DataFim { get; set; }


        public List<CartaoDiaViewModel> Dias { get; set; } = new();
    }

    public class CartaoDiaViewModel
    {
        public DateOnly Data { get; set; }

        public string? DiaSemana { get; set; }

        public TimeOnly E1 { get; set; }
        public TimeOnly S1 { get; set; }

        public TimeOnly E2 { get; set; }
        public TimeOnly S2 { get; set; }

        public TimeOnly E3 { get; set; }
        public TimeOnly S3 { get; set; }

        public TimeOnly E4 { get; set; }
        public TimeOnly S4 { get; set; }

        public TimeOnly E5 { get; set; }
        public TimeOnly S5 { get; set; }

        public bool Compensado { get; set; }
        public bool AlmocoLivre { get; set; }
        public bool Folga { get; set;  }
        public bool Neutro { get; set; }

    
    }
}
