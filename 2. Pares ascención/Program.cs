using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2. Pares_ascención
{
    internal class Program
    {
        static int aux = 1;
        static void ascender(int num)
        {

            if (aux == num)
            {
                Console.WriteLine(num);
            }
            else
            {
                if(aux % 2 == 0)
                {
                    Console.WriteLine(aux);
                }
                aux++;
                ascender(num);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el numero a mostrar los pares");
            if (!int.TryParse(Console.ReadLine(), out int num) || num <= 0)
            {
                Console.WriteLine("Numero no válido, intente de nuevo");
            }
            ascender(num);
        }
    }
}
