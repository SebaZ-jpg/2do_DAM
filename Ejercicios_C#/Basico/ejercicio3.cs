using System;
using System.Collections.Generic;

class Mochila
{
    // Campo privado de solo lectura: el diccionario se crea una vez.
    // StringComparer.Ordinal ordena las claves por código de carácter (A-Z antes que a-z).
    private readonly SortedDictionary<string, int> objetos =
        new SortedDictionary<string, int>(StringComparer.Ordinal);

    // Constante: máximo de objetos que caben en la mochila
    private const int Capacidad = 10;

    // Suma todas las cantidades guardadas en la mochila
    public int Total()
    {
        int suma = 0;
        foreach (int cantidad in objetos.Values)
        {
            suma += cantidad;
        }
        return suma;
    }

    // Intenta añadir un objeto; devuelve false si no cabe
    public bool Agregar(string nombre, int cantidad)
    {
        int libre = Capacidad - Total(); // espacio disponible ahora mismo

        // Control de capacidad: si se pasa del espacio libre, no se añade
        if (cantidad > libre)
        {
            Console.WriteLine($"No cabe: {nombre} x{cantidad} (libre {libre})");
            return false;
        }

        // TryGetValue con out: si la clave no existe, actual vale 0
        objetos.TryGetValue(nombre, out int actual);
        objetos[nombre] = actual + cantidad; // crea o actualiza la clave

        Console.WriteLine($"+ {nombre} x{cantidad} (total {Total()}/{Capacidad})");
        return true;
    }

    // Intenta gastar un objeto; devuelve false si no existe o no hay suficiente
    public bool Usar(string nombre, int cantidad)
    {
        // Clave inexistente o cantidad insuficiente
        if (!objetos.TryGetValue(nombre, out int actual) || actual < cantidad)
        {
            Console.WriteLine($"No tienes: {nombre}");
            return false;
        }

        if (actual == cantidad)
        {
            objetos.Remove(nombre);          // se gasta todo: se borra la clave
        }
        else
        {
            objetos[nombre] = actual - cantidad; // queda algo: se resta
        }

        Console.WriteLine($"- {nombre} x{cantidad} (total {Total()}/{Capacidad})");
        return true;
    }

    // Recorre el diccionario (ya ordenado por clave) e imprime cada objeto
    public void Mostrar()
    {
        foreach (KeyValuePair<string, int> par in objetos)
        {
            Console.WriteLine($"{par.Key} x{par.Value}");
        }
    }
}

class Program
{
    static void Main()
    {
        Mochila mochila = new Mochila();

        mochila.Agregar("Resina", 4);    // cabe: total 4
        mochila.Agregar("Mora", 3);      // cabe: total 7
        mochila.Agregar("Comida", 2);    // cabe: total 9
        mochila.Agregar("Resina", 2);    // no cabe: solo queda 1 libre
        mochila.Agregar("Espada", 1);    // cabe justo: total 10 (mochila llena)
        mochila.Usar("Mora", 3);         // cantidad exacta: se borra la clave
        mochila.Usar("Pergamino", 1);    // no existe: devuelve false
        mochila.Mostrar();               // lista ordenada por nombre
    }
}