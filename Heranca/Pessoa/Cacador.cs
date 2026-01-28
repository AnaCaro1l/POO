using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Pessoa
{
    internal class Cacador : Pessoa
    {
        public Animais Presa { get; set; }
        public Cacador(string nome, int idade, string cpf, Animais presa) : base(nome, idade, cpf){
            Presa = presa;
        }

        public override void Exibir()
        {
            base.Exibir();
            Console.WriteLine($"{Nome} é cacador de {Presa.Raca}");
        }

    }
}
