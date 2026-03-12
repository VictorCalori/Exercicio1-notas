
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boletim
{
    public class Aluno
    {
        public string Nome {  get; set; }

        public double Nota1 {  get; set; }

        public double Nota2 { get; set; }  

        public double Nota3 { get; set; }

        public double Nota4 { get; set; }


        public Aluno(string nome, double nota1, double nota2, double nota3, double nota4)
        {
            Nome = nome;
            Nota1 = nota1;
            Nota2 = nota2;
            Nota3 = nota3;
            Nota4 = nota4;
        }
         public double CalcularMedia()
        {
            return (Nota1 + Nota2 + Nota3 + Nota4) / 4;
        }

        public string VerificarAprovacao()
        {
            double media = CalcularMedia();
            return media >= 7 ? "Aprovado" : "Reprovado";
        }

        public void MostrarBoletim()
        {
            double media = CalcularMedia();
            string situacao = VerificarAprovacao();

            Console.WriteLine("---------------------");
            Console.WriteLine($"Aluno; {Nome}");
            Console.WriteLine($"Notas: {Nota1:F1}, {Nota2:F1}, {Nota3:F1}, {Nota4:F1}");
            Console.WriteLine($"Média: {media:F2}");
            Console.WriteLine($"Situação: {situacao}");
            Console.WriteLine("----------------------");
        }
     }
}
