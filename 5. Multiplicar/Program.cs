using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5.Multiplicar
{
    internal class Program
    {
        static int Multiplicar(int num1, int num2)
        {
            if(num2 == 0)
            {
                return 0;
            }
            else
            {
                return num1 + Multiplicar(num1, num2 - 1);
            }

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el primer numero a multiplicar");
        Malnum1:
            if (!int.TryParse(Console.ReadLine(), out int num1))
            {
                Console.WriteLine("Numero no válido, intente de nuevo");
                goto Malnum1;
            }
            Console.WriteLine("Ingrese el segundo numero a multiplicar");
        Malnum2:
            if (!int.TryParse(Console.ReadLine(), out int num2))
            {
                Console.WriteLine("Numero no válido, intente de nuevo");
                goto Malnum2;
            }
            Console.WriteLine(Multiplicar(num1, num2));
        }
    }
}
