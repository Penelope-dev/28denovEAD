
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace ead_28_de_nov
{
    public class ContaBancaria
    {
        public string NumeroConta { get; set; }


        public double Saldo { get; set; }


        public void Depositar(double valor)
        {
            Saldo += valor;


        }


        public void Sacar(double valor){
            if (valor <= Saldo)
            {
                Saldo -= valor;
                Console.WriteLine("saque realizado com sucesso!");
            }
            else{
                Console.WriteLine("saldo insuficiente!");
            }
        }


        public void ExibirSaldo()
        {
            Console.WriteLine($"Saldo atual: R$ {Saldo}");
        }


    }
}
