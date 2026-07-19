using System;

namespace RegistroTemperaturas
{
    class Program
    {
        static void Main(string[] args)
        {
            // Arreglo para almacenar las 7 temperaturas (Regla: Uso de arreglos)
            double[] temperaturas = new double[7];

            // Variables para los cálculos estadísticos
            double suma = 0;
            double maxTemp;
            double minTemp;
            double promedio;
            int diasEncima = 0;
            int diasDebajo = 0;

            // Encabezado según la sugerencia de salida
            Console.WriteLine("=============================");
            Console.WriteLine(" REGISTRO DE TEMPERATURAS");
            Console.WriteLine("=============================");

            // 1. CAPTURA Y VALIDACIÓN DE DATOS
            for (int i = 0; i < 7; i++)
            {
                bool entradaValida = false;

                // Ciclo para repetir la captura en caso de dato inválido
                while (!entradaValida)
                {
                    Console.Write("Ingrese la temperatura del día " + (i + 1) + ": ");
                    string? entrada = Console.ReadLine();

                    // Intenta convertir a decimal (Acepta positivos, negativos y decimales)
                    if (double.TryParse(entrada, out double temp))
                    {
                        temperaturas[i] = temp;
                        suma += temp; // Acumulador para el promedio
                        entradaValida = true; // Rompe el bucle de validación
                    }
                    else
                    {
                        Console.WriteLine("Dato inválido. Intente nuevamente.");
                    }
                }
            }

            // 2. PROCESAMIENTO DE DATOS (MÉTODOS TRADICIONALES DE ARREGLOS)

            // Inicializar valores extremos con la primera posición del arreglo
            maxTemp = temperaturas[0];
            minTemp = temperaturas[0];

            // Determinar el valor máximo y mínimo recorriendo el arreglo
            for (int i = 1; i < 7; i++)
            {
                if (temperaturas[i] > maxTemp)
                {
                    maxTemp = temperaturas[i];
                }
                if (temperaturas[i] < minTemp)
                {
                    minTemp = temperaturas[i];
                }
            }

            // Calcular el promedio semanal
            promedio = suma / 7;

            // Contar días por encima y por debajo del promedio semanal
            for (int i = 0; i < 7; i++)
            {
                if (temperaturas[i] > promedio)
                {
                    diasEncima++;
                }
                else if (temperaturas[i] < promedio)
                {
                    diasDebajo++;
                }
            }

            // 3. DESPLIEGUE DEL RESUMEN EXACTO
            Console.WriteLine();
            Console.WriteLine("========= RESUMEN =========");
            Console.WriteLine();

            // Mostrar el listado completo de temperaturas almacenadas
            for (int i = 0; i < 7; i++)
            {
                Console.WriteLine("Día " + (i + 1) + ": " + temperaturas[i].ToString("0.0") + " °C");
            }

            Console.WriteLine();
            Console.WriteLine("Temperatura más alta: " + maxTemp.ToString("0.0") + " °C");
            Console.WriteLine("Temperatura más baja: " + minTemp.ToString("0.0") + " °C");
            Console.WriteLine("Promedio semanal: " + promedio.ToString("0.00") + " °C");
            Console.WriteLine();
            Console.WriteLine("Días por encima del promedio: " + diasEncima);
            Console.WriteLine("Días por debajo del promedio: " + diasDebajo);

            // Evita el cierre inmediato de la consola en Visual Studio
            Console.ReadLine();
        }
    }
}
