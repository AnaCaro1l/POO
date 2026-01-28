using System;
using ConsoleApp1;
using ConsoleApp1.Pessoa;

namespace MyCompiler
{
    class Program
    {
        static void Main(string[] args)
        {
            Tigre tigre = new Tigre("Rajah", "Tigre-siberiano", "Nenhum", 4, 4);
            Golfinho golfinho = new Golfinho("Flipper", "Golfinho-riscado", "Orcas", 3, 0);
            Tutor tutor = new Tutor("Ana", 24, "123.456.789-10", tigre, tigre);
            Cacador cacador = new Cacador("Carol", 19, "098.765.432-01", golfinho);

            tigre.Exibir();
            tigre.Comunicar();
            tigre.Alimentar();
            tigre.Locomover();
            Console.WriteLine();

            golfinho.Exibir();
            golfinho.Comunicar();
            golfinho.Alimentar();
            golfinho.Locomover();
            Console.WriteLine();

            tutor.Exibir();
            cacador.Exibir();
        }
    }
}
