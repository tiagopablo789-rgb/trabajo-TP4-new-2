using System;

namespace ContadorDeVocales
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Creamos las variables para contar cada vocal por separado
            int cantidadA = 0;
            int cantidadE = 0;
            int cantidadI = 0;
            int cantidadO = 0;
            int cantidadU = 0;

            Console.WriteLine("=== CONTADOR DE VOCALES ===");
            Console.Write("Ingresá una frase o palabra: ");

            string textoOriginal = Console.ReadLine();

            // 2. Pasamos todo a minúsculas para no tener que preguntar por 'A' mayúscula y 'a' minúscula
            string textoMinusculas = textoOriginal.ToLower();

            // 3. Recorremos el texto letra por letra
            foreach (char letra in textoMinusculas)
            {
                // Usamos if y else if para ir clasificando la letra. 
                // También tenemos en cuenta las tildes por si escriben palabras como "árbol" o "canción".
                if (letra == 'a' || letra == 'á')
                {
                    cantidadA = cantidadA + 1;
                }
                else if (letra == 'e' || letra == 'é')
                {
                    cantidadE = cantidadE + 1;
                }
                else if (letra == 'i' || letra == 'í')
                {
                    cantidadI = cantidadI + 1;
                }
                else if (letra == 'o' || letra == 'ó')
                {
                    cantidadO = cantidadO + 1;
                }
                else if (letra == 'u' || letra == 'ú')
                {
                    cantidadU = cantidadU + 1;
                }
            }

            // 4. Mostramos los resultados finales
            Console.WriteLine("\n=== RESULTADOS ===");
            Console.WriteLine("En tu texto aparecieron:");
            Console.WriteLine("- Letra A: " + cantidadA + " veces.");
            Console.WriteLine("- Letra E: " + cantidadE + " veces.");
            Console.WriteLine("- Letra I: " + cantidadI + " veces.");
            Console.WriteLine("- Letra O: " + cantidadO + " veces.");
            Console.WriteLine("- Letra U: " + cantidadU + " veces.");

            // Un pequeño extra: sumar el total de vocales
            int totalVocales = cantidadA + cantidadE + cantidadI + cantidadO + cantidadU;
            Console.WriteLine("-------------------------");
            Console.WriteLine("Total de vocales: " + totalVocales);
            Console.WriteLine("=========================\n");

            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}