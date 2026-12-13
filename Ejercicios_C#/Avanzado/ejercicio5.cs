using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task<int> CargarDistritoAsync(
        string nombre,
        int ms,
        int tamano)
    {
        // Simula el tiempo de carga del distrito.
        await Task.Delay(ms);

        // Una carga vacía se considera un error.
        if (tamano <= 0)
        {
            throw new InvalidOperationException(
                "distrito vacio: " + nombre);
        }

        // Cada unidad de tamaño equivale a 3 MB.
        return tamano * 3;
    }

    static async Task MainAsync()
    {
        string[] nombres =
        {
            "Watson",
            "Heywood",
            "Pacifica",
            "Santo Domingo",
            "Badlands"
        };

        int[] retardos = { 25, 10, 20, 5, 15 };
        int[] tamanos = { 30, 45, 0, 20, 55 };

        List<Task<int>> tareas = new List<Task<int>>();

        // Se crean todas las tareas antes de esperar por cualquiera.
        for (int i = 0; i < nombres.Length; i++)
        {
            tareas.Add(CargarDistritoAsync(
                nombres[i],
                retardos[i],
                tamanos[i]));
        }

        try
        {
            // Espera a que todas terminen. Si alguna falla,
            // WhenAll lanza una excepción al completar las tareas.
            await Task.WhenAll(tareas);
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine($"Aviso: {e.Message}");
        }

        int total = 0;
        int fallidos = 0;

        // Se recorre la lista original, no el orden de finalización.
        for (int i = 0; i < tareas.Count; i++)
        {
            if (tareas[i].IsFaulted)
            {
                fallidos++;

                string mensaje = tareas[i].Exception!
                    .InnerException!
                    .Message;

                Console.WriteLine($"{nombres[i]}: ERROR ({mensaje})");
            }
            else
            {
                int resultado = tareas[i].Result;
                total += resultado;

                Console.WriteLine($"{nombres[i]}: {resultado} MB");
            }
        }

        Console.WriteLine($"Total cargado: {total} MB");
        Console.WriteLine($"Chunks fallidos: {fallidos}");
    }

    static void Main()
    {
        // Espera la tarea asíncrona desde el punto de entrada síncrono.
        MainAsync().GetAwaiter().GetResult();
    }
}