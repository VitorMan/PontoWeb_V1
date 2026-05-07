using System;
using System.Data;
using PontoWeb.Data;

namespace TestesDasLogicas
{
    public class TestesDasLogicas : Controller
    {


        public static void Main(string[] args)
        {
            Console.WriteLine("opa");

            testeTimeSpan();
            Console.ReadLine();
        }


        public async void Create(int FuncionarioId, DateOnly Inicio, DateOnly Fim)
        {
            PontoWeb.Data.AppDbContext _context;
            
            var Funcionario = _context.Funcionarios(). Find(FuncionarioId);
            if (Funcionario != null)
            {
                int n = 0;
                List<CalculosModel> calculo = new List<CalculosModel>();
                for (var data = Inicio; data <= Fim; data = data.AddDays(1))
                {
                    Console.WriteLine("\n\n Inicio = " + Inicio.ToString() + "\n Fim =" + Fim.ToString() + "\n Paremetro for = " + data.ToString());
                    var HorarioNumeroAnt = _context.Horarios.FirstOrDefault(i => i.Id == Funcionario.HorarioId);
                    var HorarioNumero = HorarioNumeroAnt.Numero;
                    if (HorarioNumero != null)
                    {
                        var HorarioList = _context.Horarios.Where(n => n.Numero == HorarioNumero).ToList();
                        Console.WriteLine("\n\n HorarioList[n].DiaDaSemana.ToString() == " + HorarioList[n].DiaDaSemana.ToString() + "\n");
                        Console.WriteLine("data.DayOfWeek.ToString() == " + data.DayOfWeek.ToString());
                        Console.WriteLine("\n\n");

                        var DiaDaSemana = new BatidasController(_context).TraduzDiaDaSemanaInteiro(data.DayOfWeek);
                        foreach (var i in HorarioList)
                        {
                            Console.WriteLine("IGUALDADE == " + i.DiaDaSemana.ToString().Equals(DiaDaSemana) + "\n");
                            Console.WriteLine("AND i.DiaDaSemana.ToString() == " + i.DiaDaSemana.ToString());
                            Console.WriteLine("DiaDaSemana == " + DiaDaSemana + "\n");
                        }
                        var Horario = HorarioList.FirstOrDefault(d => d.DiaDaSemana.ToString().Equals(DiaDaSemana));

                        if (Horario == null)
                        {
                            Console.WriteLine("Horario == null");
                            return;
                        }
                        calculo.Add(new CalculosModel
                        {
                            Data = data,
                            Carga = (Horario.Saida1 - Horario.Entrada1)
                            + (Horario.Saida2 - Horario.Entrada2)
                            + (Horario.Saida3 - Horario.Entrada3)
                            + (Horario.Saida4 - Horario.Entrada4)
                            + (Horario.Saida5 - Horario.Entrada5),
                        });

                        var batidas = _context.CartaoPonto.Where(i => i.Data >= Inicio)
                        .Where(i => i.Data <= Fim)
                        .Where(i => i.FuncionarioId == FuncionarioId).ToList();
                        foreach (var batida in batidas)
                        {
                            var calculos = CalculaHoras(calculo[n].Carga, Horario, batida);//Normais Extras Faltas
                            calculo[n].Normais = calculos[0];//Normais Extras Faltas
                            calculo[n].Extras = calculos[1];//Normais Extras Faltas
                            calculo[n].Faltas = calculos[2];
                            calculo[n].Noturno = calculos[3];

                        }
                    }
                }
                _context.Calculos.AddRange(calculo);
                _context.SaveChanges();
                Console.WriteLine("\n\n\nSalvou\n\n\n");
            }
        }


        static void TesteDateonly()
        {
            DateOnly inicio = new DateOnly(2026, 04, 01);
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(inicio);
                inicio = inicio.AddDays(1);
            }
            Console.ReadLine();
        }
        static void testeTimeSpan()
        {
            var data = new TimeSpan(0, 0, 0);
            Console.WriteLine(data);
            data += new TimeSpan(24,0,0);
            Console.WriteLine(data);
            data -= new TimeSpan(4,0,0);
            Console.WriteLine(data);


        }
    }
}