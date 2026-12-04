using System;
using System.Collections.Generic;

// Clase Entrenador: propiedades de solo lectura y una calculada
class Entrenador
{
    // Solo lectura: se asignan únicamente en el constructor
    public string Nombre { get; }
    public int Victorias { get; }
    public int Empates { get; }

    // Propiedad calculada: no se almacena, se obtiene al consultarla
    public int Puntos
    {
        get { return Victorias * 3 + Empates; }
    }

    public Entrenador(string nombre, int victorias, int empates)
    {
        Nombre = nombre;
        Victorias = victorias;
        Empates = empates;
    }
}

class Program
{
    static void Mostrar(List<Entrenador> lista)
    {
        // Caso límite: lista vacía -> mensaje y fin
        if (lista.Count == 0)
        {
            Console.WriteLine("Sin entrenadores");
            return;
        }

        // Orden: Puntos de mayor a menor; si empatan, Nombre ascendente
        lista.Sort((a, b) =>
        {
            int cmp = b.Puntos.CompareTo(a.Puntos); // b antes que a => descendente
            if (cmp != 0)
            {
                return cmp;
            }
            return string.CompareOrdinal(a.Nombre, b.Nombre); // desempate por nombre
        });

        int posicion = 1;   // la posición empieza en 1
        int suma = 0;       // acumulador de victorias

        foreach (Entrenador e in lista)
        {
            Console.WriteLine($"{posicion}. {e.Nombre} - {e.Puntos} pts ({e.Victorias} V, {e.Empates} E)");
            suma += e.Victorias; // se suma durante el recorrido
            posicion++;
        }

        Console.WriteLine($"Victorias totales: {suma}");
    }

    static void Main()
    {
        // Lista creada en el orden indicado en el enunciado
        List<Entrenador> lista = new List<Entrenador>
        {
            new Entrenador("Ash", 4, 1),
            new Entrenador("Misty", 3, 4),
            new Entrenador("Brock", 2, 2),
            new Entrenador("Gary", 5, 0),
            new Entrenador("Serena", 0, 3)
        };

        Mostrar(lista);                       // lista con datos
        Mostrar(new List<Entrenador>());      // lista vacía
    }
}