using System;

namespace TraductorMorse
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Armamos nuestro diccionario casero usando dos arreglos paralelos
            char[] letras = {
                'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm',
                'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z',
                '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', ' '
            };

            string[] morse = {
                ".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--",
                "-.", "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--..",
                "-----", ".----", "..---", "...--", "....-", ".....", "-....", "--...", "---..", "----.", "/"
            };

            Console.WriteLine("=== TRADUCTOR A CÓDIGO MORSE ===");
            Console.Write("Ingresá la frase a traducir: ");

            // Pasamos todo a minúsculas porque nuestro arreglo 'letras' está en minúscula
            string frase = Console.ReadLine().ToLower();

            string fraseTraducida = "";

            // 2. Recorremos letra por letra la frase del usuario
            foreach (char caracter in frase)
            {
                bool loEncontre = false;

                // 3. Buscamos en qué posición (índice) está esa letra en nuestro arreglo
                for (int i = 0; i < letras.Length; i++)
                {
                    if (caracter == letras[i])
                    {
                        // Si encontramos la letra, sumamos el código Morse que está en la misma posición (i)
                        // Le agregamos un espacio al final para separar cada código
                        fraseTraducida = fraseTraducida + morse[i] + " ";
                        loEncontre = true;

                        // Una vez que la encontramos, usamos break para no seguir buscando sin sentido
                        break;
                    }
                }

                // 4. Si el usuario ingresó un símbolo raro que no está en la lista (ej: un signo de pregunta o una letra con tilde)
                if (loEncontre == false)
                {
                    fraseTraducida = fraseTraducida + "? ";
                }
            }

            Console.WriteLine("\n=== RESULTADO ===");
            Console.WriteLine(fraseTraducida);
            Console.WriteLine("=================\n");

            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}