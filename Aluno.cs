using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace ead_28_de_nov
{
    public class Aluno
    {
        public string Nome { get; set; }


        public double Nota1 { get; set; }


        public double Nota2 { get; set; }


        public double CalcularMedia()
        {
            return (Nota1 + Nota2) /2;
        }


        public string VerificarSituacao()
        {
            double media = CalcularMedia();


            if (media < 6)
                return "Reprovado";


            else if (media  == 6)
                return "Recuperacao";


            else
                return "Aprovado";


        }
    }
}
