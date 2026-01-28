using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1;

namespace ConsoleApp1.Pessoa
{
    internal class Tutor : Pessoa
    {
        public Animais Pet { get; set; }
        public Animais RacaPet { get; set; } 
        public Tutor(string nome, int idade, string cpf, Animais pet, Animais racaPet) : base(nome, idade, cpf){
            Pet = pet;
            RacaPet = racaPet;
        }
        public override void Exibir()
        {
            base.Exibir();
            Console.WriteLine($"{Nome} é tutor(a) do pet {Pet.Nome} da raça {RacaPet.Raca}");
        }

    }
}
