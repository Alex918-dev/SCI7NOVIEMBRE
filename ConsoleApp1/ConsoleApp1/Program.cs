using System; //CODIGO SSI
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SEGURIDAD;



namespace SSCI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool acceso = Class1.IniciarSesion();

            if (!acceso) return;


            Random random = new Random();
         
            int opcion;
            double s1 = 0, s2 = 0, s3 = 0, s4 = 0;
            int h1, h2, h3, h4;



            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("═══════════════════════════════════════════════════════════");
                Console.WriteLine("       SISTEMA CONTRA INCENDIOS INTELIGENTE - SCI          ");
                Console.WriteLine("═══════════════════════════════════════════════════════════");
                Console.ResetColor();
                Console.WriteLine("[1] Mostrar zonas de sensores");
                Console.WriteLine("[2] Mostrar Leyenda de estado de Temperaturas");
                Console.WriteLine("[3] Ejecutar monitoreo de temperatura");
                Console.WriteLine("[4] Restablecer sistema");
                Console.WriteLine("[0] Salir");
                Console.Write("\nSeleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        MostrarMapaSensores();
                        break;


                    case 2:
                        MostrarLeyenda();
                        break;

                    case 3:
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("=== MONITOREO EN TIEMPO REAL ===");
                        Console.WriteLine("Presione ENTER para detener el monitoreo...\n");
                        Console.ResetColor();

                        // Inicialización
                        s1 = s2 = s3 = s4 = 25;

                        // Variables para el nivel de humo
                        h1 = h2 = h3 = h4 = 0;

                        while (!Console.KeyAvailable)
                        {
                            // Temperaturas aleatorias
                            s1 = random.Next(25, 101);
                            s2 = random.Next(25, 101);
                            s3 = random.Next(25, 101);
                            s4 = random.Next(25, 101);

                            // Niveles de humo aleatorios (0 a 100%)
                            h1 = random.Next(0, 101);
                            h2 = random.Next(0, 101);
                            h3 = random.Next(0, 101);
                            h4 = random.Next(0, 101);

                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("=== MONITOREO EN TIEMPO REAL ===");
                            Console.WriteLine("Presione ENTER para detener el monitoreo...\n");
                            Console.ResetColor();

                            // Mostrar datos por zona
                            MostrarZonaConHumo("Zona A - Generador", s1, (int)h1);
                            MostrarZonaConHumo("Zona B - Sala de control", s2, (int)h2);
                            MostrarZonaConHumo("Zona C - Almacén combustible", s3, (int)h3);
                            MostrarZonaConHumo("Zona D - Transformadores", s4, (int)h4);

                            Console.WriteLine("\n═════════════════════════════════════════");

                            // Verificar zonas críticas
                            if (s1 > 50 || s2 > 50 || s3 > 50 || s4 > 50 || h1 > 60 || h2 > 60 || h3 > 60 || h4 > 60)
                            {
                              
                                EmergenciaFuego(s1, s2, s3, s4);
                            }
                            else
                            {
                             
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Sistema estable. Todas las zonas seguras.");
                                Console.ResetColor();
                            }

                            Console.WriteLine("═════════════════════════════════════════");
                            Thread.Sleep(5000);
                        }

                        while (Console.KeyAvailable)
                            Console.ReadKey(true);

                        Console.WriteLine("\nMonitoreo detenido. Presione ENTER para continuar...");
                        Console.ReadLine();
                        break;


                    case 4:
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Restableciendo sistema...");
                       
                        Thread.Sleep(1200);
                        Console.WriteLine("Sistema restablecido con éxito.");
                        Console.ResetColor();
                        Thread.Sleep(800);
                        break;

                    case 0:
                        Console.WriteLine("\nCerrando el sistema...");
                        Thread.Sleep(800);
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        Console.ResetColor();
                        Thread.Sleep(1000);
                        break;
                }

            } while (opcion != 0);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nGracias por confiar en SCI Systems");
            Console.WriteLine("Protegiendo instalaciones con tecnología inteligente");
            Console.ResetColor();
        }

        // === Mostrar mapa de sensores ===
        static void MostrarMapaSensores()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== UBICACIÓN REALISTA DE SENSORES EN EL EDIFICIO ===\n");
            Console.ResetColor();

            Console.WriteLine("             CENTRO DE MONITOREO             ");
            Console.WriteLine("─────────────────────────────────────────────");

            Console.WriteLine("\n Piso 4 - Área de transformadores");
            Console.WriteLine(" ┌─────────────────────────────────────────┐");
            Console.WriteLine(" │  Sensor 4: Transformadores              │");
            Console.WriteLine(" │  Estado: Operativo                      │");
            Console.WriteLine(" └─────────────────────────────────────────┘");

            Console.WriteLine("\n Piso 3 - Almacén de combustible");
            Console.WriteLine(" ┌─────────────────────────────────────────┐");
            Console.WriteLine(" │  Sensor 3: Combustible                  │");
            Console.WriteLine(" │  Estado: Operativo                      │");
            Console.WriteLine(" └─────────────────────────────────────────┘");

            Console.WriteLine("\n Piso 2 - Sala de control");
            Console.WriteLine(" ┌─────────────────────────────────────────┐");
            Console.WriteLine(" │  Sensor 2: Sala de control              │");
            Console.WriteLine(" │  Estado: Operativo                      │");
            Console.WriteLine(" └─────────────────────────────────────────┘");

            Console.WriteLine("\n Piso 1 - Generador principal");
            Console.WriteLine(" ┌─────────────────────────────────────────┐");
            Console.WriteLine(" │  Sensor 1: Generador                    │");
            Console.WriteLine(" │  Estado: Operativo                      │");
            Console.WriteLine(" └─────────────────────────────────────────┘");

            Console.WriteLine("\n─────────────────────────────────────────────");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" Todos los sensores activos y reportando correctamente.");
            Console.ResetColor();

            Console.WriteLine("\nPresione ENTER para volver al menú...");
            Console.ReadLine();
        }


        static void MostrarLeyenda()

        {
            Console.Clear();
            Console.OutputEncoding = System.Text.Encoding.UTF8; //EMOGI
            Console.WriteLine("\n═════════════════════════════════════════");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("📋 LEYENDA DE ESTADO DE ZONAS:");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("🟢 Verde  → Temperatura estable (0°C - 50°C)");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("🔴 Rojo   → Temperatura crítica (51°C o más)");
            Console.ResetColor();

            Console.WriteLine("═════════════════════════════════════════\n");
            Console.WriteLine("\nPresione ENTER para volver al menú...");
            Console.ReadLine();
        }
        // === Emergencia fuego ===
        static void EmergenciaFuego(double s1, double s2, double s3, double s4)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(" ¡EMERGENCIA! ");
            Console.ResetColor();

            MostrarZonasCriticas(s1, s2, s3, s4);
            SonidoAlarma();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.OutputEncoding = System.Text.Encoding.UTF8; //EMOGI
            Console.WriteLine("\nLuces estroboscópicas: ACTIVADAS ⚠️");
            Console.ResetColor();
        }

        // === Mostrar zonas críticas ===
        static void MostrarZonasCriticas(double s1, double s2, double s3, double s4)
        {


            Console.OutputEncoding = System.Text.Encoding.UTF8; //EMOGI
            if (s1 > 50) Console.WriteLine("Zona A (Generador principal) crítica - Temperatura excedida. 🚨");
            if (s2 > 50) Console.WriteLine("Zona B (Sala de control) crítica - Temperatura excedida. 🚨");
            if (s3 > 50) Console.WriteLine("Zona C (Almacén combustible) crítica - Temperatura excedida. 🚨");
            if (s4 > 50) Console.WriteLine("Zona D (Transformadores) crítica - Temperatura excedida. 🚨");



        }

        static void SonidoAlarma()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.Beep(900, 250);
                Console.Beep(1200, 250);
                Thread.Sleep(200);
            }
        }

        static void EstadoSistema(bool alarmaActiva)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("=== ESTADO DEL SISTEMA ===\n");
            Console.ResetColor();

            if (alarmaActiva)
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8; //EMOGI
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ALARMA: ACTIVADA 🔥");
                Console.WriteLine("Luces estroboscópicas: ACTIVADAS ⚠️");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Sistema operativo y sin alertas.");
                Console.WriteLine("Luces de emergencia: APAGADAS");
                Console.ResetColor();
            }

            Console.WriteLine("\nPresione ENTER para volver...");
            Console.ReadLine();
        }

        // === Mostrar temperatura por zona ===
        static void MostrarTemperaturaZona(string zona, double temp)
        {
            if (temp <= 50)
                Console.ForegroundColor = ConsoleColor.Green;
            else
                Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine($"{zona}: {temp}°C");
            Console.ResetColor();
        }
        // Nueva función para mostrar temperatura y nivel de humo
        static void MostrarZonaConHumo(string nombreZona, double temperatura, int humo)
        {
            Console.Write($"{nombreZona}: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"Temperatura {temperatura}°C  ");
            Console.ResetColor();

            // Temperatura alta
            if (temperatura > 60)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("⚠ Alta temperatura  ");
                Console.ResetColor();
            }

            // Mostrar nivel de humo
            Console.Write($"| Humo: {humo}% ");

            // Humo alto
            if (humo > 60)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("⚠ Alto nivel de humo");
                Console.ResetColor();
            }

            Console.WriteLine();
        }
    

    }
}