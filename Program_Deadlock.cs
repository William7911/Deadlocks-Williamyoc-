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
            Console.WriteLine("=== DEMO DE INTERBLOQUEO (Deadlock) ===");
            Console.WriteLine("P1 bloqueará A y luego intentará B; P2 bloqueará B y luego intentará A.");
            Console.WriteLine("Observe que el programa quedará colgado (deadlock).");
            Console.WriteLine();

            Thread p1 = new Thread(Proceso1) { Name = "Proceso 1" };
            Thread p2 = new Thread(Proceso2) { Name = "Proceso 2" };

            p1.Start();
            p2.Start();

            // Join nunca termina porque ambos hilos quedan bloqueados
            p1.Join();
            p2.Join();

            Console.WriteLine("Esto nunca se imprimirá debido al interbloqueo.");
        }

        static void Proceso1()
        {
            Console.WriteLine("[P1] Intentando bloquear Recurso A...");
            lock (RecursoA)
            {
                Console.WriteLine("[P1] Recurso A bloqueado.");
                Thread.Sleep(200); // Simula trabajo

                Console.WriteLine("[P1] Intentando bloquear Recurso B...");
                lock (RecursoB)
                {
                    Console.WriteLine("[P1] Recurso B bloqueado.");
                    Console.WriteLine("[P1] Trabajo completado.");
                }
            }
        }

        static void Proceso2()
        {
            Console.WriteLine("[P2] Intentando bloquear Recurso B...");
            lock (RecursoB)
            {
                Console.WriteLine("[P2] Recurso B bloqueado.");
                Thread.Sleep(200); // Simula trabajo

                Console.WriteLine("[P2] Intentando bloquear Recurso A...");
                lock (RecursoA)
                {
                    Console.WriteLine("[P2] Recurso A bloqueado.");
                    Console.WriteLine("[P2] Trabajo completado.");
                }
            }
        }
    }
}