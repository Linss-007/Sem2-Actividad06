using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8.Palindroma
{
    internal class Program
    {
        static string Palindromo(string palabra)
        {
            if (palabra == "")
            {
                return "";
            }
            else
            {
                return Palindromo(palabra.Substring(1)) + palabra[0];
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese la palabra a verificar palindromo");
            string palabra = Console.ReadLine();
            palabra = palabra.ToLower();
            string reverso = Palindromo(palabra);
            if (reverso == palabra)
            {
                Console.WriteLine("La palabra ingresada es palindroma");
            }
            else
            {
                Console.WriteLine("La palabra no es palindroma");
            }
        }
    }
}
