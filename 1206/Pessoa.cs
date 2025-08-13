using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _1206
{
    public class Pessoa
    {
        public int Idade { get; set; }
        public string Nome { get; set; }

        public Pessoa(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }

        public void Apresentar()
        {
            Console.WriteLine($"Meu nome é {Nome} Idade: {Idade}");
        }
    }
}