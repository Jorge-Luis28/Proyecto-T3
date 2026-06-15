using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Biblioteca
{
    public class Sensores
    {
        // --- Variables Código 1 ---
        public String[] alertas = new String[9]; // Arreglo para guardar las alertas
        public int cont = 0; // Contador para las alertas
        public int s1, s2, s3, s4, s5; // Para sacar valores de los sensores

        Sonidos sonidos = new Sonidos();

        public void sensores_temp()
        {
            Random random = new Random();
            do
            {
                int sensor1 = random.Next(10, 65); s1 = sensor1; // Almacén
                int sensor2 = random.Next(10, 65); s2 = sensor2; // Máquinas 1
                int sensor3 = random.Next(10, 65); s3 = sensor3; // Sala 1
                int sensor4 = random.Next(10, 65); s4 = sensor4; // Sala 2
                int sensor5 = random.Next(10, 65); s5 = sensor5; // Máquinas 2

                // ---------------MAPA TOTALMENTE SIMÉTRICO---------------------------------------
                Console.WriteLine("╔══════════════════════════╦═══════════════════════════╗");
                Console.Write("║");
                if (sensor1 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("     S1: " + sensor1);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("     S1: " + sensor1);
                    Console.ResetColor();
                }
                Console.Write("               ║");
                if (sensor2 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("     S2: " + sensor2);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("     S2: " + sensor2);
                    Console.ResetColor();
                }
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
                if (sensor3 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("    S3: " + sensor3);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("    S3: " + sensor3);
                    Console.ResetColor();
                }
                Console.Write("  ║");
                if (sensor4 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("   S4: " + sensor4);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("   S4: " + sensor4);
                    Console.ResetColor();
                }
                Console.Write("    ║");
                if (sensor5 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("         S5: " + sensor5);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("         S5: " + sensor5);
                    Console.ResetColor();
                }
                Console.Write("            ║");
                Console.WriteLine("\n║            ║             ║                           ║");
                Console.WriteLine("║  Sala 1    ║  Sala 2     ║        Máquinas 2         ║");
                Console.WriteLine("║            ║             ║                           ║");
                Console.WriteLine("║            ║             ║                           ║");
                Console.WriteLine("╚════════════╩═════════════╩═══════════════════════════╝");

                // verificar si algun sensor supera el umbral de 57 -------------------------------------
                if (sensor1 > 57 || sensor2 > 57 || sensor3 > 57 || sensor4 > 57 || sensor5 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n ¡ALERTA DE INCENDIO DETECTADA EN LAS SIGUIENTES HABITACIONES! ");
                    if (sensor1 > 57) Console.WriteLine(" -> [Almacén] - Sensor 1: " + sensor1 + "°C");
                    if (sensor2 > 57) Console.WriteLine(" -> [Máquinas 1] - Sensor 2: " + sensor2 + "°C");
                    if (sensor3 > 57) Console.WriteLine(" -> [Sala 1] - Sensor 3: " + sensor3 + "°C");
                    if (sensor4 > 57) Console.WriteLine(" -> [Sala 2] - Sensor 4: " + sensor4 + "°C");
                    if (sensor5 > 57) Console.WriteLine(" -> [Máquinas 2] - Sensor 5: " + sensor5 + "°C");
                    Console.ResetColor();

                    sonidos.Bomberos();
                    break;
                }

                Thread.Sleep(1000);
                Console.Clear();
            } while (true);
        }
        public void sensores_temp2()
        {
            Random random = new Random();
            do
            {
                int sensor1 = random.Next(10, 65); s1 = sensor1;
                int sensor2 = random.Next(10, 65); s2 = sensor2;
                int sensor3 = random.Next(10, 65); s3 = sensor3;
                int sensor4 = random.Next(10, 65); s4 = sensor4;

                // ---------------MAPA TOTALMENTE SIMÉTRICO---------------------------------------
                Console.WriteLine("╔══════════════════════════╦═══════════════════════════╗");
                Console.Write("║");
                if (sensor1 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("     S1: " + sensor1);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("     S1: " + sensor1);
                    Console.ResetColor();
                }
                Console.Write("               ║");
                if (sensor2 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("     S2: " + sensor2);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("     S2: " + sensor2);
                    Console.ResetColor();
                }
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
                if (sensor3 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("    S3: " + sensor3);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("    S3: " + sensor3);
                    Console.ResetColor();
                }
                Console.Write("  ║");
                if (sensor4 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("             S4: " + sensor4);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("             S4: " + sensor4);
                    Console.ResetColor();
                }

                Console.Write("                      ║");
                Console.WriteLine("\n║            ║                                         ║");
                Console.WriteLine("║            ║                                         ║");
                Console.WriteLine("║  Almacén   ║            Máquinas 4                   ║");
                Console.WriteLine("║            ║                                         ║");
                Console.WriteLine("╚════════════╩═════════════════════════════════════════╝");

                // verificar si algun sensor supera el umbral de 57-------------------------------------
                if (sensor1 > 57 || sensor2 > 57 || sensor3 > 57 || sensor4 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n ¡ALERTA DE INCENDIO DETECTADA EN LAS SIGUIENTES SECCIONES! ");
                    if (sensor1 > 57) Console.WriteLine(" -> [Almacén Superior] - Sensor 1: " + sensor1 + "°C");
                    if (sensor2 > 57) Console.WriteLine(" -> [Máquinas 3] - Sensor 2: " + sensor2 + "°C");
                    if (sensor3 > 57) Console.WriteLine(" -> [Almacén Inferior] - Sensor 3: " + sensor3 + "°C");
                    if (sensor4 > 57) Console.WriteLine(" -> [Máquinas 4] - Sensor 4: " + sensor4 + "°C");
                    Console.ResetColor();

                    sonidos.Bomberos();
                    break;
                }

                Thread.Sleep(1000);
                Console.Clear();
            }
            while (true);
        }

        public void sensores_temp3()
        {
            Random random = new Random();
            do
            {
                int sensor1 = random.Next(10, 65); s1 = sensor1;
                int sensor2 = random.Next(10, 65); s2 = sensor2;
                int sensor3 = random.Next(10, 65); s3 = sensor3;

                // ---------------MAPA TOTALMENTE SIMÉTRICO---------------------------------------
                Console.WriteLine("╔══════════════════════════╦═══════════════════════════╗");
                Console.Write("║");
                if (sensor1 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("     S1: " + sensor1);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("     S1: " + sensor1);
                    Console.ResetColor();
                }
                Console.Write("               ║");
                if (sensor2 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("     S2: " + sensor2);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("     S2: " + sensor2);
                    Console.ResetColor();
                }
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
                if (sensor3 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("                         S3: " + sensor3);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("                         S3: " + sensor3);
                    Console.ResetColor();
                }
                Console.Write("                       ║");
                Console.WriteLine("\n║                                                      ║");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("║                      Almacén                         ║");
                Console.WriteLine("║                                                      ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");

                // verificar si algun sensor supera el umbral de 57-------------------------------------
                if (sensor1 > 57 || sensor2 > 57 || sensor3 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n ¡ALERTA DE INCENDIO DETECTADA EN LAS SIGUIENTES ÁREAS! ");
                    if (sensor1 > 57) Console.WriteLine(" -> [Almacén Principal] - Sensor 1: " + sensor1 + "°C");
                    if (sensor2 > 57) Console.WriteLine(" -> [Máquinas 5] - Sensor 2: " + sensor2 + "°C");
                    if (sensor3 > 57) Console.WriteLine(" -> [Almacén General] - Sensor 3: " + sensor3 + "°C");
                    Console.ResetColor();

                    sonidos.Bomberos();
                    break;
                }

                Thread.Sleep(1000);
                Console.Clear();
            }
            while (true);
        }

        public void MostrarPlano()
        {
            Random random = new Random();
            do
            {
                // Solo el piso seleccionado varía su temperatura; los demás se quedan en 20°C
                int PISO3 = random.Next(10, 65);
                int PISO2 = random.Next(10, 65);
                int PISO1 = random.Next(10, 65);

                // Asignación a las variables globales de la clase
                s3 = PISO3;
                s2 = PISO2;
                s1 = PISO1;

                // ------------------ DIBUJO DEL PLANO TOTALMENTE ALINEADO ------------------
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("          ┌─────────────────────────┐");
                Console.WriteLine("         /                           \\");
                Console.WriteLine("        /                             \\");
                Console.WriteLine("       /_______________________________\\");
                Console.WriteLine("       │                               │");

                // PISO 3
                Console.Write("       │      PISO 3          ");
                if (PISO3 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("S3: " + PISO3);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("S3: " + PISO3);
                }
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("   │");

                Console.WriteLine("       │                               │");
                Console.WriteLine("       ├───────────────────────────────┤");
                Console.WriteLine("       │                               │");

                // PISO 2
                Console.Write("       │      PISO 2          ");
                if (PISO2 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("S2: " + PISO2);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("S2: " + PISO2);
                }
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("   │");

                Console.WriteLine("       │                               │");
                Console.WriteLine("       ├───────────────────────────────┤");
                Console.WriteLine("       │                               │");

                // PISO 1
                Console.Write("       │      PISO 1          ");
                if (PISO1 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("S1: " + PISO1);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("S1: " + PISO1);
                }
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("   │");

                Console.WriteLine("       │                               │");
                Console.WriteLine("       │      ┌──┐            ┌──┐     │");
                Console.WriteLine("       │      │SE│            │SE│     │");
                Console.WriteLine("       └──────┴──┴────────────┴──┴─────┘");
                Console.ResetColor();

                // ------------------ CONDICIÓN DE ALERTA ------------------
                if (PISO1 > 57 || PISO2 > 57 || PISO3 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n ¡ALERTA CRÍTICA: EDIFICIO EN CONATO DE INCENDIO! ");
                    if (PISO1 > 57) Console.WriteLine(" -> [PISO 1] En situación de riesgo masivo (" + PISO1 + "°C)");
                    if (PISO2 > 57) Console.WriteLine(" -> [PISO 2] En situación de riesgo masivo (" + PISO2 + "°C)");
                    if (PISO3 > 57) Console.WriteLine(" -> [PISO 3] En situación de riesgo masivo (" + PISO3 + "°C)");
                    Console.ResetColor();

                    // Regresa al método de sonido original
                    sonidos.ReproducirAlerta();
                    break;
                }

                System.Threading.Thread.Sleep(1000);
                Console.Clear();

            } while (true);
        }

        public void alerta_temp()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("┌─────────────────────────────────────────────┐");
                Console.Write("|");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("        ¡ALERTA DE TEMPERATURA!              ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("|");
                Console.WriteLine("├─────────────────────────────────────────────┤");
                Console.Write("|");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("   Luces estroboscópicas encendidas ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("         |");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\n|");
                Console.BackgroundColor = ConsoleColor.Yellow;
                Console.Write("\t\t              ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red; Console.Write("\n|");
                Console.BackgroundColor = ConsoleColor.Yellow;
                Console.Write("\t\t              ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\n|");
                Console.BackgroundColor = ConsoleColor.Yellow;
                Console.Write("\t\t              ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red; Console.Write("\n|");
                Console.BackgroundColor = ConsoleColor.Yellow;
                Console.Write("\t\t              ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |");
                Console.WriteLine("\n├─────────────────────────────────────────────┤");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("|");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("           Evacuando personal");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |\n");
                Console.Write("|");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("                                             ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("|");
                Console.WriteLine("└─────────────────────────────────────────────┘");
                Console.Beep(1500, 250); // Tono alto
                Console.Beep(1000, 250); // Tono bajo
                Thread.Sleep(80);
                //-------------------------------------------------------------------------------
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("┌─────────────────────────────────────────────┐");
                Console.Write("|");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("        ¡ALERTA DE TEMPERATURA!              ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("|");
                Console.WriteLine("├─────────────────────────────────────────────┤");
                Console.Write("|");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("   Luces estroboscópicas encendidas ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("         |");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\n|");
                Console.BackgroundColor = ConsoleColor.DarkYellow;
                Console.Write("\t\t              ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red; Console.Write("\n|");
                Console.BackgroundColor = ConsoleColor.DarkYellow;
                Console.Write("\t\t              ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\n|");
                Console.BackgroundColor = ConsoleColor.DarkYellow;
                Console.Write("\t\t              ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red; Console.Write("\n|");
                Console.BackgroundColor = ConsoleColor.DarkYellow;
                Console.Write("\t\t              ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n├─────────────────────────────────────────────┤");
                Console.Write("|");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("           Evacuando personal");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |\n");
                Console.Write("|");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("                                             ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("|");
                Console.WriteLine("└─────────────────────────────────────────────┘");
                Console.Beep(1500, 250); // Tono alto
                Console.Beep(1000, 250); // Tono bajo
                Thread.Sleep(80);
                //-------------------------------------------------------------------------------
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("┌─────────────────────────────────────────────┐");
                Console.Write("|");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("        ¡ALERTA DE TEMPERATURA!              ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("|");
                Console.WriteLine("├─────────────────────────────────────────────┤");
                Console.Write("|");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("   Luces estroboscópicas encendidas ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("         |");
                Console.Write("\n|");
                Console.BackgroundColor = ConsoleColor.Red;
                Console.Write("\t\t              ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\n|");
                Console.BackgroundColor = ConsoleColor.Red;
                Console.Write("\t\t              ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\n|");
                Console.BackgroundColor = ConsoleColor.Red;
                Console.Write("\t\t              ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red; Console.Write("\n|");
                Console.BackgroundColor = ConsoleColor.Red;
                Console.Write("\t\t              ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |");
                Console.WriteLine("\n├─────────────────────────────────────────────┤");
                Console.Write("|");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("           Evacuando personal");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("                |\n");
                Console.Write("|");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("                                             ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("|");
                Console.WriteLine("└─────────────────────────────────────────────┘");
                Console.Beep(1500, 250); // Tono alto
                Console.Beep(1000, 250); // Tono bajo
                Thread.Sleep(80);
            }
        }
    }
}