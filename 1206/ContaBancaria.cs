using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _1206
{
    public class ContaBancaria
    {
        public string Titular { get; set; }
        public int Numero { get; set; }
        public double Saldo { get; private set; }

        public void Deposito(double quantia)
        {
            Saldo += quantia;
        }
        public void Saque(double quantia)
        {
            Saldo = Saldo - quantia - 5;
        }

        public ContaBancaria(int numero, string titular, double saldo)
        {
            Numero = numero;
            Titular = titular;
            Saldo = saldo;
        }


    }
}