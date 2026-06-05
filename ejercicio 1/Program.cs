using System;

namespace InscripcionPrevias
{
    // 1. Definimos el "registro" para las Materias
    class Materia
    {
        public string NombreMateria;
        public string Modalidad;
        public int Anio;
    }

    // 2. Definimos el "registro" para el Alumno
    class Alumno
    {
        public string Apellido;
        public string Nombre;
        public string DNI;

        // Creamos un arreglo de tamaño 3 para limitar la cantidad máxima
        public Materia[] Materias = new Materia[3];
        public int CantidadAnotadas = 0; // Para saber cuántas materias va cargando
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Creamos un "nuevo" alumno en la memoria para empezar a llenarlo de datos
            Alumno estudiante = new Alumno();

            Console.WriteLine("=== SISTEMA DE INSCRIPCIÓN A PREVIAS ===");
            Console.WriteLine("Carga de datos del alumno");
            Console.WriteLine("----------------------------------------");

            Console.Write("Apellido: ");
            estudiante.Apellido = Console.ReadLine();

            Console.Write("Nombre: ");
            estudiante.Nombre = Console.ReadLine();

            Console.Write("DNI: ");
            estudiante.DNI = Console.ReadLine();

            Console.WriteLine("\n=== INSCRIPCIÓN DE MATERIAS ===");
            Console.WriteLine("Recordá: Solo podés inscribir hasta un máximo de 3 materias.\n");

            string continuar = "S";

            // El bucle sigue mientras el usuario quiera (S) Y mientras no haya llegado a 3 materias
            while (continuar == "S" && estudiante.CantidadAnotadas < 3)
            {
                // Creamos una nueva materia en blanco
                Materia nuevaMateria = new Materia();

                Console.WriteLine("Materia #" + (estudiante.CantidadAnotadas + 1));

                Console.Write("  -> Nombre de la materia (Ej. Matemática): ");
                nuevaMateria.NombreMateria = Console.ReadLine();

                Console.Write("  -> Modalidad (Ej. Informática): ");
                nuevaMateria.Modalidad = Console.ReadLine();

                Console.Write("  -> Año (Ej. 3): ");
                // Intentamos convertir el texto a número para el año (simplificado sin validación compleja)
                int.TryParse(Console.ReadLine(), out nuevaMateria.Anio);

                // Guardamos la materia terminada adentro del registro del alumno
                estudiante.Materias[estudiante.CantidadAnotadas] = nuevaMateria;

                // Sumamos 1 a la cantidad de materias anotadas
                estudiante.CantidadAnotadas = estudiante.CantidadAnotadas + 1;

                // Si todavía no llegó al límite, le preguntamos si quiere seguir
                if (estudiante.CantidadAnotadas < 3)
                {
                    Console.Write("\n¿Querés anotar otra materia? (S/N): ");
                    continuar = Console.ReadLine().ToUpper(); // Pasamos a mayúscula por las dudas
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("\n¡Alcanzaste el límite máximo de 3 materias!");
                }
            }

            // --- IMPRESIÓN DEL COMPROBANTE ---
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("      COMPROBANTE DE INSCRIPCIÓN        ");
            Console.WriteLine("========================================");
            Console.WriteLine("Alumno: " + estudiante.Apellido + ", " + estudiante.Nombre);
            Console.WriteLine("DNI: " + estudiante.DNI);
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Materias inscriptas (" + estudiante.CantidadAnotadas + "/3):");

            // Recorremos el arreglo solo hasta la cantidad de materias que anotó
            for (int i = 0; i < estudiante.CantidadAnotadas; i++)
            {
                // Para no escribir tanto, guardamos la materia actual en una variable temporal
                Materia m = estudiante.Materias[i];

                Console.WriteLine("- " + m.NombreMateria + " de la Modalidad " + m.Modalidad + " del " + m.Anio + " año.");
            }
            Console.WriteLine("========================================");

            Console.WriteLine("\nPresioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}