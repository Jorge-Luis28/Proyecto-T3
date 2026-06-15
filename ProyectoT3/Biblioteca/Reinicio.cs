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
            Sensores sensores = new Sensores();
            sensores.alerta_temp();
            Console.WriteLine("Presione cualquier tecla para llamar a los bomberos...");
            Console.ReadLine();
            Console.Clear();
        }

        public void LlamarBomberos()
        {
            Console.Clear();

            // --- FASE 1: SIMULACIÓN DE MARCADO (Pitido corto de teclado) ---
            string mensajeMarcando = "Conectando con la central de emergencias (911)";
            for (int i = 0; i < 4; i++)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n\t" + mensajeMarcando);
                Console.ResetColor();

                // Pitido agudo y rápido para simular marcar un número (Frecuencia: 1200Hz, Duración: 100ms)
                Console.Beep(1200, 100);

                Thread.Sleep(400);
                mensajeMarcando += ".";
                Console.Clear();
            }

            // --- FASE 2: ENLACE Y LLAMADA (Tono largo de teléfono) ---
            for (int i = 0; i < 3; i++)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("║               ¡LLAMADA ENTRANTE AL 911!              ║");
                Console.WriteLine("║                       (   )                          ║");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");

                // Tono de llamada telefónica clásica (Frecuencia: 500Hz, Duración: 400ms)
                Console.Beep(500, 400);

                Console.Clear();

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("║               ¡LLAMADA ENTRANTE AL 911!              ║");
                Console.WriteLine("║                       (   )                          ║");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Thread.Sleep(400);
                Console.Clear();
            }

            // --- FASE 3: ANIMACIÓN DEL CAMIÓN CON SIRENA INTERMITENTE ---
            string[] camionBomberos = new string[]
            {
        "   ______  ",
        "  /|_||_\\`.__",
        " (   _    _ _\\",
        "=`-(_)--(_)-'"
            };

            for (int espacios = 0; espacios < 40; espacios += 3)
            {
                string margen = new string(' ', espacios);

                // Alternancia de luces (Rojo/Azul) y Tonos de Sirena (Agudo/Grave)
                if (espacios % 2 == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  ¡SIRENAS ACTIVADAS! - UNIDADES EN CAMINO  ");
                    Console.ResetColor();
                    ImprimirCamion(margen, camionBomberos);

                    // Tono alto de la sirena (Frecuencia: 900Hz, Duración: 150ms)
                    Console.Beep(900, 110);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("  ¡SIRENAS ACTIVADAS! - UNIDADES EN CAMINO  ");
                    Console.ResetColor();
                    ImprimirCamion(margen, camionBomberos);

                    // Tono bajo de la sirena (Frecuencia: 600Hz, Duración: 150ms)
                    Console.Beep(600, 110);
                }

                // Se redujo el sleep original (250ms) a 50ms porque el Beep ya consume 150ms de pausa
                Thread.Sleep(50);
                Console.Clear();
            }

            // --- MENSAJE FINAL DE ÉXITO ---
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n>>> ¡Bomberos despachados con éxito hacia el Almacén! <<<\n");
            Console.ResetColor();
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadLine();
            Console.Clear();
        }

        // Método auxiliar para evitar repetir el dibujo del camión en la condición de las sirenas
        private void ImprimirCamion(string margen, string[] camion)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            foreach (string linea in camion)
            {
                Console.WriteLine(margen + linea);
            }
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(new string('═', 60));
            Console.ResetColor();
        }
    }
}
