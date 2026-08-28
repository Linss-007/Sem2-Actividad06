using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4.Sumar_digitos
{
    internal class Program
    {
        static int suma = 0;
        static int SumarDigitos(int num)
        {
            if(num < 1)
            {
                return suma;
            }
            else
            {
                suma += num % 10;
                return SumarDigitos(num / 10);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el numero a sumar los digitos");
        Malnum:
            if (!int.TryParse(Console.ReadLine(), out int num))
            {
                Console.WriteLine("Numero no válido, intente de nuevo");
                goto Malnum;
            }
            int total = SumarDigitos(num);
            Console.WriteLine(total);
        }
    }
}
