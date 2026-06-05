using System;

namespace ResaltadorDeVocal
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== RESALTADOR DE VOCALES ===");

            // 1. Pedimos la frase
            Console.Write("Ingresá una frase: ");
            string frase = Console.ReadLine();

            // 2. Pedimos la vocal. Usamos ToLower() por si el usuario la escribe en mayúscula sin querer.
            Console.Write("Ingresá la vocal que querés pasar a mayúscula: ");
            string vocalIngresada = Console.ReadLine().ToLower().Trim();

            // 3. Validamos que realmente haya escrito una vocal y no cualquier otra cosa
            if (vocalIngresada == "a" || vocalIngresada == "e" || vocalIngresada == "i" || vocalIngresada == "o" || vocalIngresada == "u")
            {
                // Pasamos esa misma vocal a mayúscula para tener las dos versiones
                string vocalMayuscula = vocalIngresada.ToUpper();

                // Usamos Replace para buscar la vocal en minúscula y pisarla con la mayúscula
                string fraseModificada = frase.Replace(vocalIngresada, vocalMayuscula);

                // Mostramos el resultado
                Console.WriteLine("\n=== RESULTADO ===");
                Console.WriteLine("Frase original:   " + frase);
                Console.WriteLine("Frase modificada: " + fraseModificada);
                Console.WriteLine("=================\n");
            }
            else
            {
                Console.WriteLine("\nError: Tenés que ingresar una sola vocal válida (a, e, i, o, u).");
            }

            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}