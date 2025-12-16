using System;
namespace CineTrack
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Ingrese el tamaño deseado para filas y columnas:");
            int tamaño = Convert.ToInt32(Console.ReadLine());

            int[,] salas = new int[tamaño, tamaño];


            int[] contadorReservas = new int[1];

            int opcion = 0;

            while (opcion != 5)
            {
                Console.WriteLine("\t Menú");
                Console.WriteLine("1. Mostrar Sala");
                Console.WriteLine("2. Reservar Asiento");
                Console.WriteLine("3. Cancelar Reserva");
                Console.WriteLine("4. Ver Estadísticas");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                while (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Error. Intente de nuevo.");
                }

                switch (opcion)
                {
                    case 1:
                        MostrarSala(salas);
                        break;
                    case 2:
                        Reserva(salas, contadorReservas);
                        break;
                    case 3:
                        Cancelacion(salas, contadorReservas);
                        break;
                    case 4:
                        Estadisticas(salas, contadorReservas);
                        break;
                    case 5:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente de nuevo.");
                        break;
                }

                if (opcion != 5)
                {
                    Console.WriteLine("\nPresione Enter para continuar...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        static void MostrarSala(int[,] salas)
        {
            Console.WriteLine("\t 0 = libre  | 1 = ocupado ");

            for (int i = 0; i < salas.GetLength(0); i++)
            {
                Console.Write("Fila " + (i + 1) + ": ");
                for (int j = 0; j < salas.GetLength(1); j++)
                {
                    if (salas[i, j] == 0)
                        Console.ForegroundColor = ConsoleColor.Green;
                    else
                        Console.ForegroundColor = ConsoleColor.Red;

                    Console.Write(salas[i, j] + " ");
                    Thread.Sleep(100);
                }
                Console.WriteLine();
            }

            Console.ResetColor();
        }

        static void Reserva(int[,] salas, int[] contadorReservas)
        {
            int fila = 0;
            int columna = 0;
            Console.Write("Ingrese el número de fila a reservar: ");
            while (!int.TryParse(Console.ReadLine(), out fila))
            {
                Console.WriteLine("Error. Intente de nuevo.");
            }

            Console.Write("Ingrese el número de columna a reservar: ");
            while (!int.TryParse(Console.ReadLine(), out columna))
            {
                Console.WriteLine("Error. Intente de nuevo.");
            }

            if (salas[fila - 1, columna - 1] == 0)
            {
                salas[fila - 1, columna - 1] = 1;
                contadorReservas[0]++;

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Asiento reservado con éxito.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("El asiento ya está ocupado.");
                Console.ResetColor();
            }

            Thread.Sleep(500);
        }

        static void Cancelacion(int[,] salas, int[] contadorReservas)
        {
            int fila = 0;
            int columna = 0;
            Console.Write("Ingrese el número de fila a cancelar: ");
            while (!int.TryParse(Console.ReadLine(), out fila))
            {
                Console.WriteLine("Error. Intente de nuevo.");
            }

            Console.Write("Ingrese el número de columna a cancelar: ");
            while (!int.TryParse(Console.ReadLine(), out columna))
            {
                Console.WriteLine("Error. Intente de nuevo.");
            }

            if (salas[fila - 1, columna - 1] == 1)
            {
                salas[fila - 1, columna - 1] = 0;
                contadorReservas[0]--;

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Reserva cancelada con éxito.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("El asiento ya estaba libre.");
                Console.ResetColor();
            }

            Thread.Sleep(500);
        }

        static void Estadisticas(int[,] salas, int[] contadorReservas)
        {
            int ocupados = 0;
            int libres = 0;

            for (int i = 0; i < salas.GetLength(0); i++)
            {
                for (int j = 0; j < salas.GetLength(1); j++)
                {
                    if (salas[i, j] == 0)
                        libres++;
                    else
                        ocupados++;
                }
            }

            Console.WriteLine($"Asientos ocupados: {ocupados}");
            Console.WriteLine($"Asientos libres: {libres}");
            Console.WriteLine($"Total de reservas realizadas: {contadorReservas[0]}");
        }
    }
}