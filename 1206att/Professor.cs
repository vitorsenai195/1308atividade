using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _1206att
{
    public class Professor : Pessoa
    {
        public double Salario { get; set; }

        public Professor(string nome, int idade, double salario) : base(nome, idade)
        {
            Salario = salario;
        }
        
        public override void Apresentar()
        {
            Console.WriteLine($"Meu nome é {Nome} Idade: {Idade} Salário {Salario}");
        }
    }
}