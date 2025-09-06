using System;
using System.Threading;

namespace DeadlockDemo
{
    class Program
    {
        private static readonly object RecursoA = new object();
        private static readonly object RecursoB = new object();

        static void Main(string[] args)
        {
            Console.WriteLine("=== SOLUCIÓN: EVITAR DEADLOCK CON ORDEN GLOBAL DE BLOQUEO ===");
            Console.WriteLine("Ambos procesos bloquean los recursos en el MISMO orden: A -> B.");
            Console.WriteLine();

            Thread p1 = new Thread(() => ProcesoSeguro("P1")) { Name = "Proceso 1" };
            Thread p2 = new Thread(() => ProcesoSeguro("P2")) { Name = "Proceso 2" };

            p1.Start();
            p2.Start();

            p1.Join();
            p2.Join();

            Console.WriteLine("Fin del programa sin interbloqueo.");
        }

        // Bloqueo con orden consistente: primero A, luego B.
        static void ProcesoSeguro(string nombre)
        {
            Console.WriteLine($"[{nombre}] Intentando bloquear Recurso A...");
            lock (RecursoA)
            {
                Console.WriteLine($"[{nombre}] Recurso A bloqueado.");
                Thread.Sleep(200); // Simula trabajo

                Console.WriteLine($"[{nombre}] Intentando bloquear Recurso B...");
                lock (RecursoB)
                {
                    Console.WriteLine($"[{nombre}] Recurso B bloqueado.");
                    Console.WriteLine($"[{nombre}] Trabajo completado sin deadlock.");
                }
            }
        }
    }
}