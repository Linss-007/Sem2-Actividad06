using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3.Contar_digitos
{
    internal class Program
    {
        static int cont = 1;
        static int ContarNum(int numero)
        {
            if(numero/10 < 1)
            {
                return cont;
            }
            else
            {
                cont++;
                return ContarNum(numero/10);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el numero a contar los digitos");
        Malnum:
            if (!int.TryParse(Console.ReadLine(), out int num))
            {
                Console.WriteLine("Numero no válido, intente de nuevo");
                goto Malnum;
            }
            int digitos = ContarNum(num);
            Console.WriteLine(digitos);
        }
    }
}
