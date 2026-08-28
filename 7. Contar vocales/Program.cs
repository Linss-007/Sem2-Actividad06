using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7.Contar_vocales
{
    internal class Program
    {
        static int cont = 0;
        static int aux = 0;
        static string ContarVocal(string palabra)
        {
            if (aux == palabra.Length)
            {
                return Convert.ToString(cont);
            }
            else
            {
                if (palabra[aux] == 'a' || palabra[aux] == 'e' || palabra[aux] == 'i' || palabra[aux] == 'o' || palabra[aux] == 'u')
                {
                    cont++;
                }
                aux++;
                return ContarVocal(palabra);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese la palabra a contar las vocales");
            string palabra = Console.ReadLine();
            palabra = palabra.ToLower();
            int total = Convert.ToInt32(ContarVocal(palabra));
            Console.WriteLine("La cantidad de vocales en la palabra es de: " + total);
        }
    }
}
