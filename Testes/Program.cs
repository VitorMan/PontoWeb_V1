class Program
{
    static void Main(string[] args)
    {

        /*var HEntrada = new TimeSpan(8, 0, 0);
        var HSaida = new TimeSpan(12, 0, 0);
        var HEntrada2 = new TimeSpan(13, 0, 0);
        var HSaida2 = new TimeSpan(18, 0, 0);

        var HEntradas = new List<TimeSpan> { HEntrada, HEntrada2 };
        var HSaidas = new List<TimeSpan> { HSaida, HSaida2 };

        /////////////////////

        var Entrada1 = new TimeSpan(9, 0, 0);
        var Saida1 = new TimeSpan(12, 0, 0);
        var Entrada2 = new TimeSpan(13, 0, 0);
        var Saida2 = new TimeSpan(19, 0, 0);

        var Entradas = new List<TimeSpan> { Entrada1, Entrada2 };
        var Saidas = new List<TimeSpan> { Saida1, Saida2 };

        var Normais = (HSaida - HEntrada) + (HSaida2 - HEntrada2);
        var Extras = TimeSpan.Zero;
        var Faltas = TimeSpan.Zero;
        int n = 0;
        foreach (var Hentrada in HEntradas)
        {
            Console.WriteLine("\n\n\n\n\n" + Hentrada.CompareTo(Entradas[n]) + "\n\n\n\n\n\n");
            switch (Hentrada.CompareTo(Entradas[n]))
            {
                //case 0://igual Entrou no Horario faz nada
                //    break;
                case 1://menor Entrou Antes do Horario = Hentrada > Entrada => Extras add(Hentrada - Entrada) => Positivo
                    Extras += Hentrada - Entradas[n];
                    break;
                case -1: //maior Entrou Depois do Horario => Hentrada < Entrada => Normais SubTrai(Entrada - Hentrada) => Positivo
                    Console.WriteLine("SubTraiu : " + (Entradas[n] - Hentrada));
                    Normais -= (Entradas[n] - Hentrada);
                    Faltas += (Entradas[n] - Hentrada);
                    break;
            }
            n++;
        }
        n = 0;
        foreach (var Hsaida in HSaidas)
        {
            Console.WriteLine("\n\n\n\n\n" + Hsaida.CompareTo(Saidas[n]) + "\n\n\n\n\n\n");
            switch (Hsaida.CompareTo(Saidas[n]))
            {
                //case 0://igual Entrou no Horario faz nada
                //    break;
                case 1://maior
                    Console.WriteLine("SubTraiu : " + (Saidas[n] - Hsaida));
                    Normais -= (Saidas[n] - Hsaida);
                    Faltas += (Saidas[n] - Hsaida);
                    break;
                case -1: //menor
                    var diferenca = Saidas[n] - Hsaida;
                    Extras += (diferenca);
                    break;
            }
            n++;
        }
            Console.WriteLine("\n\n");
            Console.WriteLine("Normais: " + Normais);
            Console.WriteLine("Extras: " + Extras);
            Console.WriteLine("Faltas: " + Faltas);
        */
        TimeOnly zero = new TimeOnly(0,0,0);
        TimeOnly treze =  new TimeOnly(13,0,0);
        TimeSpan trezeSpan = new TimeSpan(13, 0, 0);
        treze = TimeOnly.FromTimeSpan(trezeSpan);
        Console.WriteLine("\n\n");
        Console.WriteLine("Zero = " + zero);
        Console.WriteLine("treze = " + treze);
        Console.WriteLine("13 - 0 = " + (treze - zero));
        Console.WriteLine("0 - 13 = " + (zero - treze));
            Console.ReadLine();


    }
}