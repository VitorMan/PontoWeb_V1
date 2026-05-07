namespace PontoWeb.ViewModels
{
    public class ImportacaoAFDViewModel
    {
        public IFormFile Arquivo { get; set; }

        public List<string> LinhasPreview { get; set; } = new();

        public int TotalLinhas { get; set; }
        public long TamanhoBytes { get; set; }

        public bool SalvarTemporario { get; set; }

        public int? EquipamentoId { get; set; }
    }
}
