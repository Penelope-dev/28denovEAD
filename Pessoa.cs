
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace ead_28_de_nov
{
    public class Pessoa
    {
        public string Nome { get; set; }


        public int Idade { get; set; }


        public string ExibirDados()
        {
            return $"{Nome}, {Idade} ANOS";
        }
    }
}
