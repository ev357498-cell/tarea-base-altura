using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tareaejercicio02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la altura: ");
            int altura = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese la base: ");
            int bas = Convert.ToInt32(Console.ReadLine());

            int resultado = (bas * altura) / 2;

            Console.WriteLine("El resultado de la base por la altura es: " + resultado);


        }
    }
}