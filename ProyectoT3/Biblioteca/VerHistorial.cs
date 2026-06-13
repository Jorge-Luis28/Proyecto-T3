using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Biblioteca
{
    public class VerHistorial
    {
        // Lista estática en memoria para almacenar los registros de la sesión actual
        // Al ser estática, conserva los datos aunque se creen nuevas instancias de VerHistorial
        private static List<string> registrosMemoria = new List<string>();

        // 1. Método para registrar los datos actuales en la lista en memoria
        public void Historial(Sensores sensores)
        {
            StringBuilder registro = new StringBuilder();
            registro.AppendLine($"[REGISTRO - {DateTime.Now:dd/MM/yyyy HH:mm:ss}]");
            registro.AppendLine($"  Piso 1 -> S1: {sensores.s1}°C | S2: {sensores.s2}°C");
            registro.AppendLine($"  Piso 2 -> S3: {sensores.s3}°C | S4: {sensores.s4}°C");
            registro.AppendLine($"  Piso 3 -> S5: {sensores.s5}°C");

            // Lógica de estado basada en el umbral crítico de 57°C
            if (sensores.s1 > 57 || sensores.s2 > 57 || sensores.s3 > 57 || sensores.s4 > 57 || sensores.s5 > 57)
            {
                registro.AppendLine("  ESTADO: ¡ALERTA DE INCENDIO DETECTADA!");
            }
            else
            {
                registro.AppendLine("  ESTADO: Sistema Estable / Monitoreo Regular.");
            }
            registro.AppendLine("----------------------------------------------------------");

            // Guardamos el texto en la lista 
            registrosMemoria.Add(registro.ToString());
        }

        // 2. Método para mostrar en pantalla todo lo acumulado hasta el momento
        public void VerHistorialM()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("========= HISTORIAL DE EVENTOS EN CONSOLA =========");
            Console.ResetColor();

            if (registrosMemoria.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\nNo hay registros guardados en esta sesión aún.");
                Console.ResetColor();
            }
            else
            {
                // Recorremos e imprimimos cada registro almacenado
                foreach (var registro in registrosMemoria)
                {
                    Console.Write(registro); // Usamos Write porque AppendLine ya trae su propio salto de línea
                }
            }

        }
    }
}