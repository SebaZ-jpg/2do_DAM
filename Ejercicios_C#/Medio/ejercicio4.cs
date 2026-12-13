using System;
using System.Collections.Generic;

// Todo objeto que pueda guardarse en el cofre debe tener nombre y peso.
interface IItem
{
    string Nombre { get; }
    int Peso { get; }
}

class Herramienta : IItem
{
    public string Nombre { get; }
    public int Peso { get; }

    public Herramienta(string nombre, int peso)
    {
        Nombre = nombre;
        Peso = peso;
    }
}

class Pocion : IItem
{
    public string Nombre { get; }
    public int Peso { get; }

    public Pocion(string nombre, int peso)
    {
        Nombre = nombre;
        Peso = peso;
    }
}

// Excepción específica para indicar que un objeto no cabe en el cofre.
class CofreLlenoException : Exception
{
    public CofreLlenoException(string mensaje) : base(mensaje)
    {
    }
}

// T puede ser Herramienta, Pocion u otra clase que implemente IItem.
class Cofre<T> where T : class, IItem
{
    // La lista puede modificarse, pero no sustituirse por otra lista.
    private readonly List<T> elementos = new List<T>();

    private readonly int pesoMax;

    public int PesoMax => pesoMax;

    // Calcula el peso actual sumando el peso de todos los elementos.
    public int PesoTotal
    {
        get
        {
            int total = 0;

            foreach (T elemento in elementos)
            {
                total += elemento.Peso;
            }

            return total;
        }
    }

    public Cofre(int pesoMax)
    {
        this.pesoMax = pesoMax;
    }

    public void Agregar(T item)
    {
        // Evita intentar consultar las propiedades de un objeto nulo.
        if (item == null)
        {
            throw new ArgumentNullException("item");
        }

        int libre = pesoMax - PesoTotal;

        // Solo se agrega si el peso cabe en el espacio disponible.
        if (item.Peso > libre)
        {
            throw new CofreLlenoException(
                $"{item.Nombre} pesa {item.Peso} y solo quedan {libre}");
        }

        elementos.Add(item);
    }

    public T Obtener(string nombre)
    {
        // Devuelve el primer elemento cuyo nombre coincide.
        foreach (T elemento in elementos)
        {
            if (elemento.Nombre == nombre)
            {
                return elemento;
            }
        }

        // Si no se encontró ninguno, informa del nombre buscado.
        throw new KeyNotFoundException("No existe: " + nombre);
    }
}

class Program
{
    // Ejecuta una acción y convierte sus posibles excepciones en mensajes.
    static void Intentar(string etiqueta, Action accion)
    {
        try
        {
            accion();
            Console.WriteLine($"{etiqueta}: ok");
        }
        catch (CofreLlenoException e)
        {
            Console.WriteLine($"{etiqueta}: LLENO - {e.Message}");
        }
        catch (KeyNotFoundException e)
        {
            Console.WriteLine($"{etiqueta}: NO ENCONTRADO - {e.Message}");
        }
        catch (Exception e)
        {
            // Captura otros errores, como el ArgumentNullException.
            Console.WriteLine($"{etiqueta}: ERROR {e.GetType().Name}");
        }
        finally
        {
            // finally se ejecuta tanto si la acción funciona como si falla.
            Console.WriteLine($"[fin de {etiqueta}]");
        }
    }

    static void Main()
    {
        var herramientas = new Cofre<Herramienta>(15);
        var pociones = new Cofre<Pocion>(6);

        Intentar("Agregar Pico", () =>
            herramientas.Agregar(new Herramienta("Pico", 6)));

        Intentar("Agregar Pala", () =>
            herramientas.Agregar(new Herramienta("Pala", 4)));

        Intentar("Agregar Hacha", () =>
            herramientas.Agregar(new Herramienta("Hacha", 7)));

        Intentar("Agregar nulo", () =>
            herramientas.Agregar(null));

        Intentar("Buscar Azada", () =>
            herramientas.Obtener("Azada"));

        Intentar("Buscar Pala", () =>
            herramientas.Obtener("Pala"));

        Intentar("Agregar Fuerza", () =>
            pociones.Agregar(new Pocion("Fuerza", 3)));

        Intentar("Agregar Rapidez", () =>
            pociones.Agregar(new Pocion("Rapidez", 3)));

        Console.WriteLine(
            $"Peso herramientas: {herramientas.PesoTotal}/{herramientas.PesoMax}");

        Console.WriteLine(
            $"Peso pociones: {pociones.PesoTotal}/{pociones.PesoMax}");
    }
}