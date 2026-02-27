using System.Data;

namespace Tarea__2_metodos_de_busqueda_programacion_III
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                Console.Write("Ingrese el tamaño que desea para la lista: ");
                int n = int.Parse(Console.ReadLine());

                int[] numeros = new int[n];

                for (int i = 0; i < n; i++)
                {
                    Console.Write("Ingrese el valor en la posición " + i + ": ");
                    numeros[i] = int.Parse(Console.ReadLine());
                }
                Console.Write("Ingrese el número a buscar: ");
                int numero = int.Parse(Console.ReadLine());

                int resultadoSec = BusquedaSecuencial(numeros, numero);

                if (resultadoSec != -1)
                    Console.WriteLine(" Busqueda Secuencial: Encontrado en posición " + resultadoSec);
                else
                    Console.WriteLine("Busqueda Secuencial: No encontrado");

                Array.Sort(numeros);

                int resultadoBin = BusquedaBinaria(numeros, numero);

                if (resultadoBin != -1)
                    Console.WriteLine(" Busqueda Binaria: Encontrado en posición " + resultadoBin);
                else
                    Console.WriteLine("Busqueda Binaria Binaria: No encontrado");
            }
            static int BusquedaSecuencial(int[] arreglo, int Buscarvalor)
            {
                for (int i = 0; i < arreglo.Length; i++)
                {
                    if (arreglo[i] == Buscarvalor)
                    {
                        return i;
                    }
                }
                return -1;
            }


            static int BusquedaBinaria(int[] arreglo, int Buscarvalor)
            {
                int izquierda = 0;
                int derecha = arreglo.Length - 1;

                while (izquierda <= derecha)
                {
                    int medio = (izquierda + derecha) / 2;

                    if (arreglo[medio] == Buscarvalor)
                    {
                        return medio;
                    }
                    else if (arreglo[medio] < Buscarvalor)
                    {
                        izquierda = medio + 1;
                    }
                    else
                    {
                        derecha = medio - 1;
                    }
                }

                return -1;
            }
        }
    }
}