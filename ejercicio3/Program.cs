using System;

namespace InversorDeFrases
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== INVERSOR DE FRASES ===");
            Console.Write("Ingresá la frase que querés dar vuelta: ");

            string fraseOriginal = Console.ReadLine();
            string fraseInvertida = ""; // Arranca vacía, acá vamos a ir pegando las letras

            // El bucle arranca en la última posición de la palabra y va restando de a 1 (i--)
            // Termina cuando llega a la posición 0 (la primera letra)
            for (int i = fraseOriginal.Length - 1; i >= 0; i--)
            {
                // Vamos sumando (concatenando) cada letra a nuestra nueva frase
                fraseInvertida = fraseInvertida + fraseOriginal[i];
            }

            Console.WriteLine("\n=== RESULTADO ===");
            Console.WriteLine("Original: " + fraseOriginal);
            Console.WriteLine("Invertida: " + fraseInvertida);
            Console.WriteLine("=================\n");

            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}