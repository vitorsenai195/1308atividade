using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _1206
{
    public class Professor : Pessoa
    {
        public int Salario { get; set; }
        
        public Professor(string nome, int idade): base(nome,idade)
        {
            Nome = nome;
            Idade = idade;
        }
    }
}