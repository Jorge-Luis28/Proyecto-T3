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

                    sonidos.ReproducirAlerta();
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

                    sonidos.ReproducirAlerta();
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

                    sonidos.ReproducirAlerta();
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
                int sensor3 = random.Next(10, 65); s3 = sensor3; // Piso 3
                int sensor2 = random.Next(10, 65); s2 = sensor2; // Piso 2
                int sensor1 = random.Next(10, 65); s1 = sensor1; // Piso 1

                // ------------------ DIBUJO DEL PLANO TOTALMENTE ALINEADO ------------------
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("          ┌─────────────────────────┐");
                Console.WriteLine("         /                           \\");
                Console.WriteLine("        /                             \\");
                Console.WriteLine("       /_______________________________\\");
                Console.WriteLine("       │                               │");

                // PISO 3
                Console.Write("       │      PISO 3          ");
                if (sensor3 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("S3: " + sensor3);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("S3: " + sensor3);
                }
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("   │");

                Console.WriteLine("       │                               │");
                Console.WriteLine("       ├───────────────────────────────┤");
                Console.WriteLine("       │                               │");

                // PISO 2
                Console.Write("       │      PISO 2          ");
                if (sensor2 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("S2: " + sensor2);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("S2: " + sensor2);
                }
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("   │");

                Console.WriteLine("       │                               │");
                Console.WriteLine("       ├───────────────────────────────┤");
                Console.WriteLine("       │                               │");

                // PISO 1
                Console.Write("       │      PISO 1          ");
                if (sensor1 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("S1: " + sensor1);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("S1: " + sensor1);
                }
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("   │");

                Console.WriteLine("       │                               │");
                Console.WriteLine("       │      ┌──┐            ┌──┐     │");
                Console.WriteLine("       │      │SE│            │SE│     │");
                Console.WriteLine("       └──────┴──┴────────────┴──┴─────┘");
                Console.ResetColor();

                // ------------------ CONDICIÓN DE ALERTA ------------------
                if (sensor1 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n ¡ALERTA CRÍTICA: EDIFICIO EN CONATO DE INCENDIO! ");
                    if (sensor1 > 57) Console.WriteLine(" -> [PISO 1] En situación de riesgo masivo (" + sensor1 + "°C)");
                    if (sensor2 > 57) Console.WriteLine(" -> [PISO 2] En situación de riesgo masivo (" + sensor2 + "°C)");
                    if (sensor3 > 57) Console.WriteLine(" -> [PISO 3] En situación de riesgo masivo (" + sensor3 + "°C)");
                    Console.ResetColor();

                    sonidos.ReproducirAlerta();
                    break;
                }
                else if (sensor2 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n ¡ALERTA CRÍTICA: EDIFICIO EN CONATO DE INCENDIO! ");
                    if (sensor1 > 57) Console.WriteLine(" -> [PISO 1] En situación de riesgo masivo (" + sensor1 + "°C)");
                    if (sensor2 > 57) Console.WriteLine(" -> [PISO 2] En situación de riesgo masivo (" + sensor2 + "°C)");
                    if (sensor3 > 57) Console.WriteLine(" -> [PISO 3] En situación de riesgo masivo (" + sensor3 + "°C)");
                    Console.ResetColor();

                    sonidos.ReproducirAlerta();
                    break;
                }
                else if (sensor3 > 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n ¡ALERTA CRÍTICA: EDIFICIO EN CONATO DE INCENDIO! ");
                    if (sensor1 > 57) Console.WriteLine(" -> [PISO 1] En situación de riesgo masivo (" + sensor1 + "°C)");
                    if (sensor2 > 57) Console.WriteLine(" -> [PISO 2] En situación de riesgo masivo (" + sensor2 + "°C)");
                    if (sensor3 > 57) Console.WriteLine(" -> [PISO 3] En situación de riesgo masivo (" + sensor3 + "°C)");
                    Console.ResetColor();

                    sonidos.ReproducirAlerta();
                    break;
                }

                System.Threading.Thread.Sleep(1000);
                Console.Clear();

            } while (true);
        }
    }
}