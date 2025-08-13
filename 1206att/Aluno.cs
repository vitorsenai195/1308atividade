using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _1206att
{
    public class Aluno : Pessoa
    {
        public double Nota { get; set; }

        public Aluno(string nome, int idade, double nota) : base(nome, idade)
        {
            Nota = nota;
        }
        
        public override void Apresentar()
        {
            Console.WriteLine($"Meu nome é {Nome} Idade: {Idade} Nota:{Nota}");
        }
    }
}