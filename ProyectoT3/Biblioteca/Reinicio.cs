using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Biblioteca
{
    public class Reinicio
    {
        public String[] alertas = new String[9]; // Arreglo para guardar las alertas
        public int cont = 0; // Contador para las alertas
        public int s1, s2, s3, s4, s5; // Para sacar valores de los sensores

        public void ReinicioSensore()
        {
            Console.WriteLine("Presione cualquier tecla para reiniciar los sensores...");
            Console.ReadLine();
            Console.Clear();
        }

        public void SensoresReiniciar()
        {
            // El ciclo for inicia en 60, se ejecuta mientras sea mayor o igual a 50, y disminuye de 1 en 1
            for (int valor = 60; valor >= 50; valor--)
            {
                // Asignamos el valor actual del bucle a los sensores
                s1 = s2 = s3 = s4 = s5 = valor;

                // ---------------MAPA-------------------------------------------------------------
                Console.WriteLine("╔══════════════════════════╦═══════════════════════════╗");
                Console.Write("║");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("    S1: " + s1);
                Console.ResetColor();

                Console.Write("                ║");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("     S2: " + s2);
                Console.ResetColor();
                Console.Write("                ║");
                Console.WriteLine("\n║                          ║                           ║");
                Console.WriteLine("║                          ║                           ║");
                Console.WriteLine("║        Almacén           ║        Máquinas 1         ║");
                Console.WriteLine("║                          ║                           ║");
                Console.WriteLine("║                          ║    ════════════════════   ║");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("║   ═════════╣   ══════════╣    ════════════════════   ║");
                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("    S3: " + s3);
                Console.ResetColor();

                Console.Write("  ║");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("   S4: " + s4);
                Console.ResetColor();

                Console.Write("    ║");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("         S5: " + s5);
                Console.ResetColor();

                Console.Write("            ║");
                Console.WriteLine("\n║            ║             ║                           ║");
                Console.WriteLine("║  Sala 1    ║  Sala 2     ║        Máquinas 2         ║");
                Console.WriteLine("║            ║             ║                           ║");
                Console.WriteLine("║            ║             ║                           ║");
                Console.WriteLine("╚════════════╩═════════════╩═══════════════════════════╝");

                Thread.Sleep(600); // Pausa para que la cuenta regresiva sea fluida
                Console.Clear();
            }

            // MENSAJE DE ÉXITO
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n>>> ¡Reinicio exitoso en Almacén y Máquinas 5! <<<\n");
            Console.ResetColor();
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadLine();
            Console.Clear();
        }

        public void SensoresReiniciar2()
        {
            for (int valor = 60; valor >= 50; valor--)
            {
                s1 = s2 = s3 = s4 = valor;

                // ---------------MAPA-------------------------------------------------------------
                Console.WriteLine("╔══════════════════════════╦═══════════════════════════╗");
                Console.Write("║");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("     S1: " + s1);
                Console.ResetColor();

                Console.Write("               ║");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("     S2: " + s2);
                Console.ResetColor();

                Console.Write("                ║");
                Console.WriteLine("\n║                          ║                           ║");
                Console.WriteLine("║                          ║                           ║");
                Console.WriteLine("║        Almacén           ║        Máquinas 3         ║");
                Console.WriteLine("║                          ║                           ║");
                Console.WriteLine("║                          ║    ════════════════════   ║");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("║   ═════════╣   ══════════╝    ════════════════════   ║");
                Console.Write("║");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("    S3: " + s3);
                Console.ResetColor();

                Console.Write("  ║");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("             S4: " + s4);
                Console.ResetColor();

                Console.Write("                      ║");
                Console.WriteLine("\n║            ║                                         ║");
                Console.WriteLine("║            ║                                         ║");
                Console.WriteLine("║  Almacén   ║            Máquinas 4                   ║");
                Console.WriteLine("║            ║                                         ║");
                Console.WriteLine("╚════════════╩═════════════════════════════════════════╝");

                Thread.Sleep(600);
                Console.Clear();
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n>>> ¡Reinicio exitoso en Almacén y Máquinas 5! <<<\n");
            Console.ResetColor();
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadLine();
            Console.Clear();
        }

        public void SensoresReiniciar3()
        {
            for (int valor = 60; valor >= 50; valor--)
            {
                s1 = s2 = s3 = valor;

                // ---------------MAPA-------------------------------------------------------------
                Console.WriteLine("╔══════════════════════════╦═══════════════════════════╗");
                Console.Write("║");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("     S1: " + s1);
                Console.ResetColor();

                Console.Write("               ║");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("     S2: " + s2);
                Console.ResetColor();

                Console.Write("                ║");
                Console.WriteLine("\n║                          ║                           ║");
                Console.WriteLine("║                          ║                           ║");
                Console.WriteLine("║        Almacén           ║        Máquinas 5         ║");
                Console.WriteLine("║                          ║                           ║");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("║  ═════════════════════════    ════════════════════   ║");
                Console.Write("║");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("                         S3: " + s3);
                Console.ResetColor();

                Console.Write("                       ║");
                Console.WriteLine("\n║                                                      ║");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("║                      Almacén                         ║");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");

                Thread.Sleep(600);
                Console.Clear();
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n>>> ¡Reinicio exitoso en Almacén y Máquinas 5! <<<\n");
            Console.ResetColor();
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadLine();
            Console.Clear();
        }
    }
}