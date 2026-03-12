using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boletim
{
   class Program
    {
        static void Main(string[] args)
        {
            Aluno aluno1 = new Aluno("Calori", 9.0, 10.0, 5.0,9.5);
           

            Console.WriteLine("==BOLETIM ESCOLAR");
            aluno1.MostrarBoletim(); 
         
                
         }
    }
}
