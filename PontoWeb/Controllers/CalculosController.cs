using Humanizer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PontoWeb.Data;
using PontoWeb.Models;

namespace PontoWeb.Controllers
{
    public class CalculosController : Controller
    {
        private readonly AppDbContext _context;

        public CalculosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: CalculosController
        public ActionResult Index()
        {
            Create(7, new DateOnly(2026, 04, 01), new DateOnly(2026, 04, 20));

            return View();
        }

        // POST: CalculosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async void Create(int FuncionarioId, DateOnly Inicio, DateOnly Fim)
        {
            var Funcionario = _context.Funcionarios.Find(FuncionarioId);
            if (Funcionario != null)
            {
                int n = 0;
                List<CalculosModel> calculo = new List<CalculosModel>();
                for (var data = Inicio; data <= Fim; data = data.AddDays(1))
                {
                    //Console.WriteLine("\n\n Inicio = " + Inicio.ToString() + "\n Fim =" + Fim.ToString() +"\n Paremetro for = "+data.ToString());
                    var HorarioNumeroAnt = _context.Horarios.FirstOrDefault(i => i.Id == Funcionario.HorarioId);
                    var HorarioNumero = HorarioNumeroAnt.Numero;
                    if (HorarioNumero != null)
                    {
                        var HorarioList = _context.Horarios.Where(n => n.Numero == HorarioNumero).ToList();
                        //Console.WriteLine("\n\n HorarioList[n].DiaDaSemana.ToString() == " + HorarioList[n].DiaDaSemana.ToString() + "\n");
                        //Console.WriteLine("data.DayOfWeek.ToString() == " + data.DayOfWeek.ToString());
                        //Console.WriteLine("\n\n");

                        var DiaDaSemana = new BatidasController(_context).TraduzDiaDaSemanaInteiro(data.DayOfWeek);
                        foreach(var i in HorarioList)
                        {
                            //Console.WriteLine("IGUALDADE == "+i.DiaDaSemana.ToString().Equals(DiaDaSemana)+"\n");
                            //Console.WriteLine("AND i.DiaDaSemana.ToString() == " + i.DiaDaSemana.ToString());
                            //Console.WriteLine("DiaDaSemana == " + DiaDaSemana +"\n");
                        }
                        var Horario = HorarioList.FirstOrDefault(d => d.DiaDaSemana.ToString().Equals(DiaDaSemana));

                        if (Horario == null)
                        {
                            Console.WriteLine("Horario == null");
                            return;
                        }
                        var padrao = new TimeSpan(0, 0, 0);
                        TimeSpan? entrada1, entrada2, entrada3, entrada4, entrada5;
                        TimeSpan? saida1, saida2, saida3, saida4, saida5;

                        entrada1 = Horario.Entrada1; if (entrada1 == null) entrada1 = new TimeSpan(0, 0, 0);
                        entrada2 = Horario.Entrada2; if (entrada2 == null) entrada2 = new TimeSpan(0, 0, 0);
                        entrada3 = Horario.Entrada3; if (entrada3 == null) entrada3 = new TimeSpan(0, 0, 0);
                        entrada4 = Horario.Entrada4; if (entrada4 == null) entrada4 = new TimeSpan(0, 0, 0);
                        entrada5 = Horario.Entrada5; if (entrada5 == null) entrada5 = new TimeSpan(0, 0, 0);

                        saida1 = Horario.Saida1; if (saida1 == null) saida1 = new TimeSpan(0, 0, 0);
                        saida2 = Horario.Saida2; if (saida2 == null) saida2 = new TimeSpan(0, 0, 0);
                        saida3 = Horario.Saida3; if (saida3 == null) saida3 = new TimeSpan(0, 0, 0);
                        saida4 = Horario.Saida4; if (saida4 == null) saida4 = new TimeSpan(0, 0, 0);
                        saida5 = Horario.Saida5; if (saida5 == null) saida5 = new TimeSpan(0, 0, 0);


                        calculo.Add(new CalculosModel
                            {
                                Data = data,
                                Carga = ((TimeSpan)saida1 - (TimeSpan)entrada1)
                                + ((TimeSpan)saida2 - (TimeSpan)entrada2)
                                + ((TimeSpan)saida3 - (TimeSpan)entrada3)
                                + ((TimeSpan)saida4 - (TimeSpan)entrada4)
                                + ((TimeSpan)saida5 - (TimeSpan)entrada5)
                            });
                        
                        var batidas = _context.CartaoPonto.Where(i => i.Data >= Inicio)
                        .Where(i => i.Data <= Fim)
                        .Where(i => i.FuncionarioId == FuncionarioId).ToList();
                        foreach(var batida in batidas)
                        {
                            var calculos = CalculaHoras(calculo[n].Carga, Horario, batida);//Normais Extras Faltas
                            calculo[n].Normais = calculos[0];//Normais Extras Faltas
                            calculo[n].Extras = calculos[1];//Normais Extras Faltas
                            calculo[n].Faltas = calculos[2];//Normais Extras Faltas
                            calculo[n].Noturno = calculos[3];//Normais Extras Faltas
                            Console.WriteLine("\n\n\n batida do dia "+batida.Data.ToString("dd/MM/yyyy"));
                            Console.WriteLine("\n\n Normais: " + calculo[n].Normais);
                            Console.WriteLine("\n\n Extras: " + calculo[n].Extras);
                            Console.WriteLine("\n\n Faltas: " + calculo[n].Faltas);
                            Console.WriteLine("\n Noturno: " + calculo[n].Noturno);

                        }
                    }
                }
                //_context.Calculos.AddRange(calculo);
                //_context.SaveChanges();
                //Console.WriteLine("\n\n\nSalvou\n\n\n");
            }
        }
        /// <summary>
        /// Faz os calculos das horas  Normais, Extras, Faltas
        /// </summary>
        /// <param name="carga"></param>
        /// <param name="horario"></param>
        /// <param name="batidas"></param>
        /// <returns>
        /// retorna uma lista com os index: 
        ///0 - Normais, 
        ///1 - Extras, 
        ///2 - Faltas, 
        ///3 - Noturnas
        /// </returns>
        public List<TimeSpan> CalculaHoras(TimeSpan carga, HorariosModel horario,CartaoPontoModel batidas)
        {
            
            var entradas = new[] { batidas.Entrada1, batidas.Entrada2, batidas.Entrada3, batidas.Entrada4, batidas.Entrada5 };
            var saidas = new[] { batidas.Saida1, batidas.Saida2, batidas.Saida3, batidas.Saida4, batidas.Saida5 };
            TimeSpan Normais, Extras, Faltas, Noturnas, NormaisCalculo, ExtrasCalculo, FaltasCalculo;

            
            TimeSpan horaTrabalhada = new TimeSpan(0,0,0);
            TimeOnly Entrada, Saida;
            if (horario.Compensado)
            {
                for (int i = 0; i < entradas.Length; i++)
                {
                
                    Entrada = entradas[i];
                    Saida = saidas[i];
                    if (Entrada != null && Saida != null)
                    {
                        horaTrabalhada += Entrada - Saida;
                    }
                }
                if(horaTrabalhada >= carga)
                {
                    Normais = carga;
                    Extras = horaTrabalhada - carga;
                    Faltas = new TimeSpan(0, 0, 0);
                }
                else
                {
                    Normais = horaTrabalhada;
                    Extras = new TimeSpan(0, 0, 0);
                    Faltas = carga - horaTrabalhada;
                }

                //TimeOnly NormaisTO = TimeOnly.FromTimeSpan(Normais);
                //TimeOnly ExtrasTO = TimeOnly.FromTimeSpan(Extras);
                //TimeOnly FaltasTO = TimeOnly.FromTimeSpan(Faltas);

                List<TimeSpan> Calculos = new List<TimeSpan>() { Normais, Extras, Faltas};
                //for (int i = 0; i < Calculos.Count; i++)
                //{
                //    TimeOnly min = new TimeOnly(0, 0, 0);
                //    if (Calculos[i] < min)
                //    {
                //        Calculos[i] = min;
                //    }
                //}

                return Calculos;
            }
            else
            {
                var HEntradas = new[] { horario.Entrada1, horario.Entrada2, horario.Entrada3, horario.Entrada4, horario.Entrada5 };
                var HSaidas = new[] { horario.Saida1, horario.Saida2, horario.Saida3, horario.Saida4, horario.Saida5 };
                //    
                // 1. Inicialize sempre com Zero
                NormaisCalculo = TimeSpan.Zero;
                Normais = TimeSpan.Zero;
                Faltas = TimeSpan.Zero;
                Extras = TimeSpan.Zero;
                Noturnas = TimeSpan.Zero;

                int n = 0;
                foreach (var Hentrada in HEntradas)
                {
                    //Console.WriteLine("\n\n\n\n\n" + Hentrada.CompareTo(entradas[n]) + "\n\n\n\n\n\n");
                    // Horario > Entrada ? TeveExtra : TeveFalta
                    // TeveExtra Horario - Entrada
                    switch (TimeOnly.FromTimeSpan((TimeSpan)Hentrada).CompareTo(entradas[n]))
                    {
                        //case 0://igual Entrou no Horario faz nada
                        //    break;
                        case 1://maior
                            NormaisCalculo = TimeOnly.FromTimeSpan((TimeSpan)Hentrada) - entradas[n];
                            Normais =Normais - NormaisCalculo;
                            FaltasCalculo = entradas[n] - TimeOnly.FromTimeSpan((TimeSpan)Hentrada);
                            Faltas += FaltasCalculo;
                            break;
                        case -1: //menor
                            ExtrasCalculo = TimeOnly.FromTimeSpan((TimeSpan)Hentrada) - entradas[n];
                            Extras += ExtrasCalculo;
                            break;
                    }
                    n++;
                }
                n = 0;
                foreach (var Hsaida in HSaidas)
                {
                    //Console.WriteLine("\n\n\n\n\n" + Hsaida.CompareTo(Saidas[n]) + "\n\n\n\n\n\n");
                    // Horario > Saida ? TeveFalta : TeveExtra
                    // TeveFalta Horario - Saida
                    switch (TimeOnly.FromTimeSpan((TimeSpan)Hsaida).CompareTo(saidas[n]))
                    {
                        //case 0://igual Entrou no Horario faz nada
                        //    break;
                        case 1://maior
                            Console.WriteLine("SubTraiu : " + (saidas[n] - TimeOnly.FromTimeSpan((TimeSpan)Hsaida)));
                            NormaisCalculo = saidas[n] - TimeOnly.FromTimeSpan((TimeSpan)Hsaida);
                            Normais = Normais + NormaisCalculo;
                            FaltasCalculo = TimeOnly.FromTimeSpan((TimeSpan)Hsaida) - saidas[n];
                            Faltas += FaltasCalculo;
                            break;
                        case -1: //menor
                            ExtrasCalculo = saidas[n] - TimeOnly.FromTimeSpan((TimeSpan)Hsaida);
                            Extras += ExtrasCalculo;
                            break;
                    }
                    n++;
                }
                /*
                //for(int i =0; i< entradas.Count(); i++)
                //{
                //    var inicioNoturno = new TimeOnly(22, 0, 0);
                //    var fimNoturno = new TimeOnly(5, 0, 0);
                //    fimNoturno.AddHours(24);

                //    if (entradas[i] > inicioNoturno)
                //    {
                //        if (saidas[i]>inicioNoturno && saidas[i]<fimNoturno)
                //        {
                //            if (saidas[i]>new TimeOnly(23, 59) && saidas[i]<new TimeOnly(0,1,0)
                //            {
                //                Noturnas += entradas[i] - 
                                
                //            }
                //        }
                //    }
                //}


                //for (int i = 0; i < horarioEntradas.Length; i++)
                //{
                //    var hEntradaOficial = horarioEntradas[i];
                //    var hSaidaOficial = horarioSaidas[i];
                //    var hEntradaReal = entradas[i] - TimeOnly.MinValue;
                //    var hSaidaReal = saidas[i] - TimeOnly.MinValue;



                //    // Se a saída real for menor que a entrada (virou o dia), adiciona 24h
                //    if (hSaidaReal < hEntradaReal) hSaidaReal += TimeSpan.FromDays(1);

                //    // Cálculo de Trabalho Efetivo (dentro do horário previsto)
                //    var inicioTrabalho = hEntradaReal > hEntradaOficial ? hEntradaReal : hEntradaOficial;
                //    var fimTrabalho = hSaidaReal < hSaidaOficial ? hSaidaReal : hSaidaOficial;

                //    var periodoNormal = fimTrabalho - inicioTrabalho;
                //    if (periodoNormal > TimeSpan.Zero) Normais += periodoNormal;

                //    // Cálculo de Faltas
                //    if (hEntradaReal > hEntradaOficial) Faltas += hEntradaReal - hEntradaOficial;
                //    if (hSaidaReal < hSaidaOficial) Faltas += hSaidaOficial - hSaidaReal;

                //    // Cálculo de Extras
                //    if (hEntradaReal < hEntradaOficial) Extras += hEntradaOficial - hEntradaReal;
                //    if (hSaidaReal > hSaidaOficial) Extras += hSaidaReal - hSaidaOficial;
                //}
                */
                // 2. Correção da Lista de Retorno (Verifique os índices)
                List<TimeSpan> Calculos = new List<TimeSpan>() {
                    Normais,
                    Extras,
                    Faltas,
                    Noturnas // Adicione aqui para evitar erro de índice 3
                };
                return Calculos;
            }
            /*
            //{

            //    var horarioEntradas = new[] { horario.Entrada1, horario.Entrada2, horario.Entrada3, horario.Entrada4, horario.Entrada5 };
            //    var horarioSaidas = new[] { horario.Saida1, horario.Saida2, horario.Saida3, horario.Saida4, horario.Saida5 };
            //    for(int i = 0; i < horarioEntradas.Length; i++)
            //    {
            //        if (horarioEntradas[i] <= new TimeSpan(0, 0, 0))
            //        {
            //            if (horarioSaidas[i] <= new TimeSpan(0, 0, 0))
            //            {
            //                horarioEntradas[i] = TimeOnly.MinValue - new TimeOnly(0, 0, 0);
            //                horarioSaidas[i] = TimeOnly.MinValue - new TimeOnly(0, 0, 0); 

            //            }
            //        }
            //    }

            //    for(int n = 0; n < horarioEntradas.Length; n++)
            //    {
            //        if (horarioEntradas[n] < horarioSaidas[n])
            //        {
            //            horarioSaidas[n] += TimeSpan.FromDays(1);
            //        }
            //    }
            //    Normais = new TimeSpan(0,0,0);

            //    Faltas = new TimeSpan(0, 0, 0);
            //    Extras = new TimeSpan(0, 0, 0);
            //    for (int i= 0; i < horarioEntradas.Length; i++)
            //    {
            //        Entrada = entradas[i];
            //        Saida = saidas[i];

            //        var HorarioEntrada = horarioEntradas[i];
            //        var HorarioSaida = horarioSaidas[i];

            //        var timespanEntrada = Entrada - TimeOnly.MinValue;
            //        var timespanSaida = Saida - TimeOnly.MinValue;
            //        if (timespanEntrada == HorarioEntrada && timespanSaida == HorarioSaida)
            //        {
            //            Normais += timespanSaida - timespanEntrada;
            //        }
            //        else
            //        {
            //            // --- Lógica de Entrada ---
            //            if (timespanEntrada < HorarioEntrada)
            //            {
            //                // Entrou mais cedo: ganha extras do momento que chegou até o horário oficial
            //                Extras += HorarioEntrada - timespanEntrada;
            //                // O trabalho "Normal" começa a contar a partir do horário oficial
            //                Normais += timespanSaida - HorarioEntrada;
            //            }
            //            else
            //            {
            //                // Entrou atrasado: gera falta da hora oficial até a hora que chegou
            //                Faltas += timespanEntrada - HorarioEntrada;
            //                // O trabalho "Normal" conta apenas a partir da chegada real
            //                Normais += timespanSaida - timespanEntrada;
            //            }

            //            // --- Lógica de Saída (Ajuste de Extras/Faltas na Saída) ---
            //            if (timespanSaida > HorarioSaida)
            //            {
            //                // Saiu mais tarde: a diferença entre a saída real e a oficial é Extra
            //                // (E precisamos subtrair isso do 'Normais' calculado acima para não duplicar)
            //                TimeSpan extraSaida = timespanSaida - HorarioSaida;
            //                Extras += extraSaida;
            //                Normais -= extraSaida;
            //            }
            //            else if (timespanSaida < HorarioSaida)
            //            {
            //                // Saiu mais cedo: a diferença é Falta
            //                Faltas += HorarioSaida - timespanSaida;
            //            }
            //        }

            //    //Verify:
            //    //    if (i < 5)//evita OutOfBounds pelo goto
            //    //    {

            //    //        if (horarioEntradas[i] <= new TimeSpan(0, 0, 0) )
            //    //        {
            //    //            if (horarioSaidas[i] <= new TimeSpan(0, 0, 0))
            //    //            {
            //    //                i++;
            //    //                goto Verify;
            //    //            }
            //    //        }
            //    //    }
            //    }
            //    Noturnas = TimeSpan.MinValue;

            //    TimeOnly NormaisTO = TimeOnly.FromTimeSpan(Normais);
            //    TimeOnly ExtrasTO = TimeOnly.FromTimeSpan(Extras);
            //    TimeOnly FaltasTO = TimeOnly.FromTimeSpan(Faltas);

            //    List<TimeOnly> Calculos = new List<TimeOnly>() { NormaisTO, ExtrasTO, FaltasTO};
            //    for(int i = 0; i<Calculos.Count;i++)
            //    {
            //        TimeOnly min = new TimeOnly(0, 0, 0);
            //        if (Calculos[i] < min)
            //        {
            //            Calculos[i] = min;
            //        }
            //    }
            //    foreach(var batida in entradas)
            //    {
            //        var InicioNoturno = new TimeSpan(22, 00, 00);
            //        var FimNoturno = new TimeSpan(05, 00, 00);
            //        try
            //        {
            //            TimeSpan BatidaEntrada = TimeSpan.Parse(batida.ToString());
            //                var index = entradas.IndexOf(batida);
            //            TimeSpan BatidaSaida = TimeSpan.Parse(saidas[index].ToString());

            //            if (BatidaEntrada >= InicioNoturno && BatidaEntrada <= FimNoturno)
            //            {
            //                if(BatidaSaida <= FimNoturno)
            //                {
            //                    Noturnas += BatidaSaida - BatidaEntrada;
            //                }
            //                else
            //                {
            //                    BatidaSaida = new TimeSpan(5, 0, 0).Add(TimeSpan.FromDays(1));
            //                    Noturnas += BatidaSaida - BatidaEntrada;

            //                }
            //            }
            //        } catch (ArgumentNullException ex) {
            //            Console.WriteLine("\n\n");
            //            Console.WriteLine(ex.Message);
            //            Console.WriteLine(ex.StackTrace);
            //            Console.WriteLine("\n\n");
            //        }
            //    }
            //    if (Calculos[3] < new TimeOnly(0,0,0))
            //    {
            //        Calculos[3] = new TimeOnly(0, 0, 0);
            //    }
            //    Calculos.Add(TimeOnly.FromTimeSpan(Noturnas));
            //}
            */


        }

        // POST: CalculosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public void Edit(int id, CalculosModel calculos)
        {
            

        }
        public ActionResult Recalcular(int FuncionarioId, DateOnly Inicial, DateOnly Final)
        {


            return View();
        }

    }
}
