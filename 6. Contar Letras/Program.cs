using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.Contar_Letras
{
    internal class Program
    {
        static int cont = 0;
        static int aux = 0;
        static string ContarLetra(string palabra,char letra)
        {
            if(aux == palabra.Length)
            {
                return Convert.ToString(cont);
            }
            else
            {
                if (letra == palabra[aux])
                {
                    cont ++;
                }
                aux++;
                return ContarLetra(palabra, letra);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese la palabra a buscar");
            string palabra = Console.ReadLine();
            palabra = palabra.ToLower();
            Console.WriteLine("Ingrese la letra a contar");
            char letra = char.ToLower(Convert.ToChar(Console.ReadLine()));
            int total = Convert.ToInt32(ContarLetra(palabra, letra));
            Console.WriteLine("La cantidad de veces que la letra esta en la palabra es de: " + total);
        }
    }
}
