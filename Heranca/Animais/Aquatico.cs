using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Aquatico : Animais
    {
        public string Tipo { get; } = "Aquático";

        public Aquatico(string nome, string raca, string predador, int idade, int qtdPatas)
            : base(nome, raca, predador, idade, qtdPatas)
        {
        }

        public override void Exibir()
        {
            base.Exibir();
            Console.WriteLine($"O tipo do seu animal é {Tipo}");
        }
    }
}
