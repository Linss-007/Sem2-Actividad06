using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9.Binario
{
    internal class Program
    {
        static string Binario(int num)
        {
            if(num / 2 == 1)
            {
                return Convert.ToString(num%2) + "1";
            }
            return Binario(num / 2) + (num % 2);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el numero a convertir en binario");
        MalNum:
            if (!int.TryParse(Console.ReadLine(), out int num))
            {
                Console.WriteLine("El numero no es válido, intente de nuevo");
                goto MalNum;
            }
            string binario = Binario(num);
            Console.WriteLine("El numero en binario es: " + binario);
        }
    }
}
