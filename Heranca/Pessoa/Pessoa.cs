using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Pessoa
{
    internal class Pessoa
    {
        public string Nome { get; set; }

        public int Idade { get; set; }

        public string CPF { get; set; }
        
        public Pessoa(string nome, int idade, string cpf) {
            Nome = nome;
            Idade = idade;
            CPF = cpf;
        }

        public virtual void Exibir()
        {
            Console.WriteLine($"{Nome} tem {Idade} anos e possui o CPF de número {CPF}");
        }
    }
}
