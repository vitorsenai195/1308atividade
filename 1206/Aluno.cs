using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _1206
{
    public class Aluno : Pessoa
    {
        public double Nota { get; set; }
        public Aluno(string nome, int idade): base(nome,idade)
        {
            Nome = nome;
            Idade = idade;
        }
    }
}