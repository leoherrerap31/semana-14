using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_sem14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string entrada;
            double num;
            while (true)
            {
                Console.WriteLine("Ingrese un numero con 2 decimales: ");
                entrada =Console.ReadLine();

                if (entrada.Contains("."))
                {
                    string[] x = entrada.Split('.');
                    if (x[0].Length == 1 && x[1].Length == 2)
                    {
                        Console.WriteLine("muy bien");
                    }
                    else Console.WriteLine("no cumple");
                }
                else Console.WriteLine("tiene que ser decimal");

                Console.ReadKey();
            }



        }
    }
}
