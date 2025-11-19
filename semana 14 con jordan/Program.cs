using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana_14_con_jordan
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nom1, nom2;
            while (true)
            {
                Console.WriteLine("Ingrese el primer nombre: ");
                nom1 = Console.ReadLine().Trim();
                if (!string.IsNullOrEmpty(nom1)) break;
                else Console.WriteLine("No se permite vacios. \n");
            }
            while (true)
            {
                Console.WriteLine("Ingrese el segundo nombre: ");
                nom2 = Console.ReadLine().Trim();
                if (!string.IsNullOrEmpty(nom2)) break;
                else Console.WriteLine("No se permiten vacios. \n");
            }
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("Cantidad caracteres nombre 1: " + nom1.Length);
            Console.WriteLine("Cantidad caracteres nombre 2: " + nom2.Length);
            Console.WriteLine("Nombre 1 mayusculas: " + nom1.ToUpper());
            Console.WriteLine("Nombre 2 minusculas: " + nom2.ToLower());
            if (nom1.CompareTo(nom2) == 0) Console.WriteLine("Nombres son iguales");
            else Console.WriteLine("Nombres son diferentes: ");
            if (nom1.Contains(nom2)) Console.WriteLine("si existe 'an'");
            else Console.WriteLine("No existe 'an'");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            if (nom1.IndexOf("a") != -1) Console.WriteLine("La primera pos de 'a' es " + nom1.IndexOf("a"));
            else Console.WriteLine("No existe 'a'");
            if (nom2.LastIndexOf("a") != -1) Console.WriteLine("La ultima pos de 'a' es " + nom2.LastIndexOf("a"));
            else Console.WriteLine("No existe 'a'");
            Console.WriteLine("Insertando UPN al inicio: " + nom1.Insert(0, "UPN"));
            Console.WriteLine("Insertando sistemas al final: " + nom2.Insert(nom2.Length, "Sistemas"));
            Console.ResetColor(); //Restauramos Colores
            if (nom2.Length > 5) Console.WriteLine("Eliminando desde 5ta pos: " + nom2.Remove(5));
            else Console.WriteLine("No hay almenos 5 caracteres");
            if (nom1.Contains("a")) Console.WriteLine("Reemplazando a por 0: " + nom1.Replace("a", "0"));
            else Console.WriteLine("No existe 'a'");
            if (nom1.Contains("a"))
            {
                Console.WriteLine("Division de la palabras: ");
                string[] partes = nom1.Split('a');
                for (int i = 0; i < partes.Length; i++)
                    Console.WriteLine(partes[i] + " -> ");
            }
            else Console.WriteLine("no existe 'a'");

            if (nom2.Length > 4) Console.WriteLine(("Sub cadena: " + nom2.Substring(4)));
            else Console.WriteLine("No tiene al menos 4 caracteres");

            char[] nom = nom1.ToCharArray();
            for (int i = 0; i < nom.Length; i++)
                Console.WriteLine(nom[i]);

            for (int i = nom.Length - 1; i >= 0; i--)
            Console.WriteLine(nom[i]);

            Array.Sort(nom);
            string ordenado = new string(nom);
            Console.WriteLine("\nOrdenado: " + ordenado);



            Console.ReadKey();
        }
    }
}
