using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
namespace Biblioteca
{
    public class Menu
    {
        public void Menu1()
        {
            Console.Clear();
            int opcion0;
            do
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("\t\t\t\t┌──────────────────────────────────┐");
                Console.WriteLine("\t\t\t\t|                                  |");
                Console.WriteLine("\t\t\t\t|     MONITOREO DE CORTAFUEGOS     |");
                Console.WriteLine("\t\t\t\t|                                  |");
                Console.WriteLine("\t\t\t\t└──────────────────────────────────┘");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\t\t\t\t┌──────────────────────────────────┐");
                Console.WriteLine("\t\t\t\t|                                  |");
                Console.WriteLine("\t\t\t\t|  1) Iniciar Sistema              |");
                Console.WriteLine("\t\t\t\t|  2) Salir                        |");
                Console.WriteLine("\t\t\t\t|                                  |");
                Console.WriteLine("\t\t\t\t└──────────────────────────────────┘");
                Console.ForegroundColor = ConsoleColor.Cyan;
                opcion0 = int.Parse(Console.ReadLine());
                Thread.Sleep(1000);

                //--------------------------------------------------------------------

                switch (opcion0)
                {
                    case 1:
                        for (int i = 0; i < 5; i++)
                        {
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write("\t\t\t\tCargando");
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.Write("");
                            Thread.Sleep(50);
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write("\t\t\t\tCargando");
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.Write("·");
                            Thread.Sleep(50);
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write("\t\t\t\tCargando");
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.Write("··");
                            Thread.Sleep(50);
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write("\t\t\t\tCargando");
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.Write("···");
                            Thread.Sleep(50);
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write("\t\t\t\tCargando");
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.Write("····");
                            Thread.Sleep(50);
                            Console.Clear();
                        }
                        Thread.Sleep(1000);
                        Console.ResetColor();
                        Menucito();
                        Console.Clear();
                        break;
                    case 2:
                        Console.Clear();
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opcion no valida");
                        break;
                }
            } while (opcion0 != 2);
        }
        public void Menucito()
        {
            Menu menu = new Menu();
            VerHistorial historial = new VerHistorial();
            Menu m = new Menu();
            Sensores sensores = new Sensores();
            Reinicio reinicio = new Reinicio();
            int opcion1;
            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\t\t\t\t┌──────────────┐");
                Console.WriteLine("\t\t\t\t|Menú Principal|");
                Console.WriteLine("\t\t\t\t└──────────────┘");
                Console.Write("\t\t|1) Revisar sensores \n\t\t|2) Ver historial \n\t\t|0) Salir\n\t\t");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
                opcion1 = int.Parse(Console.ReadLine());
                Console.ResetColor();

                switch (opcion1)
                {
                    case 1:
                        Console.ResetColor();
                        Console.Clear();
                        sensores.MostrarPlano();
                        Console.WriteLine("1. Piso 1");
                        Console.WriteLine("2. Piso 2");
                        Console.WriteLine("3. Piso 3");
                        Console.WriteLine("4. Salir");
                        Thread.Sleep(1000);
                        do
                        {
                            opcion1 = int.Parse(Console.ReadLine());
                            switch (opcion1)
                            {
                                case 1:
                                    Console.Clear();
                                    sensores.sensores_temp();
                                    Console.ResetColor();
                                    Console.Clear();
                                    historial.VerHistorialM();
                                    historial.Historial(sensores);
                                    Console.Clear();
                                    reinicio.ReinicioSensore();
                                    reinicio.LlamarBomberos();
                                    m.Menucito();
                                    break;
                                case 2:
                                    Console.Clear();
                                    sensores.sensores_temp2();
                                    Console.ResetColor();
                                    Console.Clear();
                                    historial.VerHistorialM();
                                    historial.Historial(sensores);
                                    Console.Clear();
                                    reinicio.ReinicioSensore();
                                    reinicio.LlamarBomberos();
                                    m.Menucito();
                                    break;
                                case 3:
                                    Console.Clear();
                                    sensores.sensores_temp3();
                                   
                                    Console.ResetColor();
                                    Console.Clear();
                                    historial.VerHistorialM();
                                    historial.Historial(sensores);
                                    Console.Clear();
                                    reinicio.ReinicioSensore();
                                    reinicio.LlamarBomberos();
                                    m.Menucito();
                                    break;
                                case 4:
                                    Console.WriteLine("SALIENDO");
                                    Console.Clear();
                                    break;
                                default:
                                    Console.WriteLine("Error");
                                    break;
                            }
                        } while (opcion1 != 4);
                        break;
                    case 2:
                        Console.Clear();
                        menu.historial();
                        Console.ReadLine();
                        m.Menucito();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo...");
                        menu.Menu1();
                        Console.Clear();
                        break;
                    default:
                        Console.WriteLine("Opcion no valida");
                        Thread.Sleep(1000);
                        break;
                }
            }
            while (opcion1 != 0);
        }
        public void historial()
        {
            VerHistorial historial = new VerHistorial();
            Menu m = new Menu();
            Sensores sensores = new Sensores();
            Reinicio reinicio = new Reinicio();
            historial.VerHistorialM();
            historial.Historial(sensores);
            Console.ReadLine();
            m.Menucito();
        }
    }
}