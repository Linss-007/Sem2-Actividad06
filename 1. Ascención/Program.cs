using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.Ascención
{
    internal class Program
    {
        static int aux = 1;
        static void ascender(int num)
        {
            
            if(aux == num)
            {
                Console.WriteLine(num);
            }
            else
            {
                Console.WriteLine(aux);
                aux++;
                ascender(num);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el numero a llegar");
            if(!int.TryParse(Console.ReadLine(), out int num) || num <= 0)
            {
                Console.WriteLine("Numero no válido, intente de nuevo");
            }
            ascender(num);
        }
    }
}
