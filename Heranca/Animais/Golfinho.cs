using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Golfinho : Aquatico
    {
        public Golfinho(string nome, string raca, string predador, int idade, int qtdPatas)
            : base(nome, raca, predador, idade, qtdPatas)
        {
        }
    }
}
