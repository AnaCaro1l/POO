using System;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Animais
    {
        public string Nome { get; set; }
        public string Raca { get; set; }
        public string Predador { get; set; }
        public int Idade { get; set; }
        public int Qtd_de_patas { get; set; }

        public Animais(string nome, string raca, string predador, int idade, int qtdPatas)
        {
            Nome = nome;
            Raca = raca;
            Predador = predador;
            Idade = idade;
            Qtd_de_patas = qtdPatas;
        }

        public virtual void Exibir()
        {
            Console.WriteLine($"Seu animal se chama {Nome}");
            Console.WriteLine($"Seu animal é da raça {Raca}");
            Console.WriteLine($"Seu animal tem {Idade} anos");

            if (Predador == "Nenhum")
            {
                Console.WriteLine("O seu animal não tem predador!");
            }
            else
            {
                Console.WriteLine($"O principal predador do seu animal é {Predador}");
            }

            if (Qtd_de_patas == 0)
            {
                Console.WriteLine("O seu animal não possui patas");
            }
            else
            {
                Console.WriteLine($"O seu animal possui {Qtd_de_patas} patas");
            }
        }

        public virtual void Comunicar()
        {
            Console.WriteLine($"O {Nome} está se comunicando");
        }

        public virtual void Alimentar()
        {
            Console.WriteLine($"O {Nome} está comendo");
        }

        public virtual void Locomover()
        {
            Console.WriteLine($"O {Nome} está se locomovendo");
        }
    }
}
