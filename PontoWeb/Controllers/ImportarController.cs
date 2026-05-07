using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PontoWeb.Data;
using PontoWeb.Models;
using PontoWeb.ViewModels;

namespace PontoWeb.Controllers
{
    public class ImportarController : Controller
    {
        private readonly AppDbContext _context;
        
        public ImportarController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Importar()
        {
            return View(nameof(Importar), new ImportacaoAFDViewModel());
        }

        private RegistrosModel? ConverterLinhaAFD1510(string linha, int? equipamentoId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(linha))
                    return null;


                string nsr = linha.Substring(0, 9);
                string tipo = linha.Substring(9, 1);

                // Só processa marcação de ponto
                if (tipo != "3") return null;

                string data = linha.Substring(10, 8);  // começa depois do tipo
                string hora = linha.Substring(18, 4);
                string pis = linha.Substring(22, 12);

                string dia = data.Substring(0, 2);
                string mes = data.Substring(2, 2);
                string ano = data.Substring(4, 4);

                string HH = hora.Substring(0, 2);
                string mm = hora.Substring(2, 2);

                DateOnly DataForm = new DateOnly(Int32.Parse(ano), Int32.Parse(mes), Int32.Parse(dia));
                TimeOnly HoraForm = new TimeOnly(Int32.Parse(HH), Int32.Parse(mm), 00);

                var dataHora = new DateTime(DataForm, HoraForm);

                int Id = _context.Registros.ToList().Count;
                var funcionario = _context.Funcionarios.FirstOrDefault(p => p.Pis == pis);
                if (funcionario != null)
                {
                    return new RegistrosModel
                    {
                        Nsr = Int32.Parse(nsr),
                        Origem = RegistrosModel.OrigemBatida.Importacao,
                        DataHora = dataHora,
                        FuncionarioDocumento = pis,
                        FuncionarioId = funcionario.Id,
                        EquipamentoId = equipamentoId ?? 1
                    };
                }
                else
                {
                    return new RegistrosModel
                    {
                        Nsr = Int32.Parse(nsr),
                        Origem = RegistrosModel.OrigemBatida.Importacao,
                        DataHora = dataHora,
                        FuncionarioDocumento = pis,
                        FuncionarioId = 0,
                        EquipamentoId = equipamentoId ?? 1
                    };
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("\n\n\n\n\n\n\n" + e.StackTrace + "\n\n\n\n\n\n\n");
                return new RegistrosModel
                {
                    Nsr = 0,
                    Origem = RegistrosModel.OrigemBatida.Importacao,
                    DataHora = DateTime.Now,
                    FuncionarioDocumento = "",
                    FuncionarioId = 0,
                    EquipamentoId = equipamentoId ?? 1
                };
            }
        }
        /// <summary>
        /// CHAT GPT
        public async Task<IActionResult> Preview(ImportacaoAFDViewModel model)
        {
                Console.WriteLine("\n\nPreview\n\n");

            if (model.Arquivo == null || model.Arquivo.Length == 0)
            {
                Console.WriteLine("\n\nArquivo Null\n\n");
                return View("Importar", model);
            }
            using var reader = new StreamReader(model.Arquivo.OpenReadStream());

            var linhas = new List<string>();
            string? linha;

            while ((linha = await reader.ReadLineAsync()) != null)
            {

                if (linha != null)
                {
                    linhas.Add(linha);
                }
            }

            model.LinhasPreview = linhas.Take(100).ToList(); // limita preview
            model.TotalLinhas = linhas.Count;
            model.TamanhoBytes = model.Arquivo.Length;

            return PartialView("ArquivoAFDPreview", model);
        }

        // IMPORTAÇÃO REAL
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Importar(ImportacaoAFDViewModel model)
        {
            if (model.Arquivo == null)
            {
                return View(nameof(Index), new CartaoPontoModel());

            }
            using var reader = new StreamReader(model.Arquivo.OpenReadStream());

            var registros = new List<RegistrosModel>();

            while (!reader.EndOfStream)
            {

                var linha = reader.ReadLine();
                if (linha != null)
                {
                    var registro = ConverterLinhaAFD1510(linha, model.EquipamentoId);
                    if (registro != null)
                    {
                        registros.Add(registro);
                        _context.Registros.Add(registro);
                    }
                }
            }
            foreach (var registro in registros)
            {
                SalvaCartao(registro);
            }
            _context.SaveChanges();

            //if (!model.SalvarTemporario)
            //{
            //    _context.Registros.AddRange(registros);
            //    await _context.SaveChangesAsync();
            //}

            return View();
        }
        public void SalvaCartao(RegistrosModel Registro)
        {
            if (Registro == null)
            {
                return;
            }

            var data = DateOnly.FromDateTime(Registro.DataHora);
            var CartaoDiaList = _context.CartaoPonto.Where(i => i.Data == data).ToList();

            if (CartaoDiaList.Count < 1)
            {
                var cartao = new CartaoPontoModel
                {
                    Data = DateOnly.FromDateTime(Registro.DataHora),
                    FuncionarioId = Registro.FuncionarioId,
                    Entrada1 = TimeOnly.FromDateTime(Registro.DataHora)
                };
                _context.CartaoPonto.Add(cartao);
                _context.SaveChanges();
            }
            else
            {
                var CartaoDia = CartaoDiaList.FirstOrDefault(i => i.FuncionarioId == Registro.FuncionarioId);
                if (CartaoDia != null)
                {
                    if (CartaoDia.Entrada1 != null)//#1
                    {
                        if (CartaoDia.Saida1 != null)//#2
                        {
                            if (CartaoDia.Entrada2 != null)//#3
                            {
                                if (CartaoDia.Saida2 != null)//#4
                                {
                                    if (CartaoDia.Entrada3 != null)//#5
                                    {
                                        if (CartaoDia.Saida3 != null)//#6
                                        {
                                            if (CartaoDia.Entrada4 != null)//#7
                                            {
                                                if (CartaoDia.Saida4 != null)//#8
                                                {
                                                    if (CartaoDia.Entrada5 != null)//#9
                                                    {
                                                        CartaoDia.Saida5 = TimeOnly.FromDateTime(Registro.DataHora); //#9
                                                        _context.CartaoPonto.Update(CartaoDia);
                                                        _context.SaveChanges();
                                                        return;
                                                    }
                                                    CartaoDia.Entrada5 = TimeOnly.FromDateTime(Registro.DataHora);//#8
                                                    _context.CartaoPonto.Update(CartaoDia);
                                                    _context.SaveChanges();
                                                    return;
                                                }
                                                CartaoDia.Saida4 = TimeOnly.FromDateTime(Registro.DataHora);//#7
                                                _context.CartaoPonto.Update(CartaoDia);
                                                _context.SaveChanges();
                                                return;
                                            }
                                            CartaoDia.Entrada4 = TimeOnly.FromDateTime(Registro.DataHora);//#6
                                            _context.CartaoPonto.Update(CartaoDia);
                                            _context.SaveChanges();
                                            return;
                                        }
                                        CartaoDia.Saida3 = TimeOnly.FromDateTime(Registro.DataHora);//#5
                                        _context.CartaoPonto.Update(CartaoDia);
                                        _context.SaveChanges();
                                        return;
                                    }
                                    CartaoDia.Entrada3 = TimeOnly.FromDateTime(Registro.DataHora);//#4
                                    _context.CartaoPonto.Update(CartaoDia);
                                    _context.SaveChanges();
                                    return;
                                }
                                CartaoDia.Saida2 = TimeOnly.FromDateTime(Registro.DataHora);//#3
                                _context.CartaoPonto.Update(CartaoDia);
                                _context.SaveChanges();
                                return;
                            }
                            CartaoDia.Entrada2 = TimeOnly.FromDateTime(Registro.DataHora);//#2
                            _context.CartaoPonto.Update(CartaoDia);
                            _context.SaveChanges();
                            return;
                        }
                        CartaoDia.Saida1 = TimeOnly.FromDateTime(Registro.DataHora);//#1
                        _context.CartaoPonto.Update(CartaoDia);
                        _context.SaveChanges();
                        return;
                    }
                }
                else
                {
                    var Rejeitada = new RegistrosRejeitadosModel
                    {
                        DataHora = Registro.DataHora,
                        EquipamentoId = Registro.EquipamentoId,
                        Nsr = Registro.Nsr,
                        Motivo = "Funcionario Não Encontrado",
                        FuncionarioId = Registro.FuncionarioId,
                        FuncionarioDocumento = Registro.FuncionarioDocumento,
                    };
                    _context.Rejeitados.Add(Rejeitada);
                    _context.SaveChanges();
                    return;
                }
            }
        }
    }
}
