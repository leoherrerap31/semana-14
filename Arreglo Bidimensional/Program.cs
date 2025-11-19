using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglo_Bidimensional
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[,] Estudiante = new string[10, 3];

            string[] arreglo = { "uno", "dos", "tres" };

            string[,] arregloEstudiantes2 = 
                { { "EST01" , "PEPITO" , "ESC" }, 
                { "EST02" , "JUANITA" , "NUT" }, 
                { "EST03" , "LUCHITO" , "ISC" }, 
                { "EST04" , "LEO" , "PSC" }, 
                {"EST05", "FLORCITA", "PSC" } };

            //Console.WriteLine("fila 1 / columna 1: " + arregloEstudiantes2[1, 1]);

            Console.WriteLine("CODIGO    NOMBRE    CARRERA");

            for (int i = 0; i < arregloEstudiantes2.GetLength(0); i++)
            {
                for (int j = 0; j < arregloEstudiantes2.GetLength(1); j++)
                {
                    Console.WriteLine(arregloEstudiantes2[i, j] + "   ");
                }
                Console.WriteLine();
            }
        }
    }
}
