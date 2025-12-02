using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace ead_28_de_nov
{
    public class Produto
    {
        public string Nome { get; set; }


        public double Preco { get; set; }


        public int Quantidade { get; set; }


        public double CalcularTotal(int Quantidade, double Preco)
        {
            return Quantidade * Preco;
        }
    }
}
