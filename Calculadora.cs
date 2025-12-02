using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace ead_28_de_nov
{
    public class Calculadora
    {
        public int N1 { get; set; }


        public int N2 { get; set; }


        public int Somar(int N1, int N2)
        {
            return N1 + N2;
        }


        public int Subtrair(int N1, int N2)
        {
            return N1 - N2;
        }


        public int Multiplicar(int N1, int N2)
        {
            return N1 * N2;
        }


        public double Dividir(int N1, int N2)
        {
            if (N2 == 0)
            {
                Console.WriteLine("divisao com 0 nao permitida!");
                return 0;
            }
            return (double) N1 / N2;
        }
    }
}
