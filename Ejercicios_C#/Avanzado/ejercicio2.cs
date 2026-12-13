using System;
using System.Collections.Generic;

// Componentes: cada uno guarda los datos de una entidad.
class Nombre
{
    public string Valor;

    public Nombre(string valor)
    {
        Valor = valor;
    }
}

class Posicion
{
    public int X;
    public int Y;

    public Posicion(int x, int y)
    {
        X = x;
        Y = y;
    }
}

class Velocidad
{
    public int Dx;
    public int Dy;

    public Velocidad(int dx, int dy)
    {
        Dx = dx;
        Dy = dy;
    }
}

// Componentes marcadores: su presencia indica una característica.
class Pesado { }
class Enemigo { }

interface IAlmacen
{
    void Quitar(int id);
}

// Un almacén contiene un componente de tipo T por entidad.
class Almacen<T> : IAlmacen where T : class
{
    private readonly SortedDictionary<int, T> componentes = new();

    public void Poner(int id, T componente)
    {
        componentes[id] = componente;
    }

    public bool Tiene(int id)
    {
        return componentes.ContainsKey(id);
    }

    public T Obtener(int id)
    {
        return componentes[id];
    }

    public void Quitar(int id)
    {
        componentes.Remove(id);
    }
}

class Mundo
{
    private readonly Dictionary<Type, IAlmacen> almacenes = new();
    private readonly List<int> vivos = new();
    private int siguienteId = 0;

    public int Vivos => vivos.Count;

    // Crea una entidad sin componentes y devuelve su identificador.
    public int Crear()
    {
        int id = siguienteId++;
        vivos.Add(id);
        return id;
    }

    // Devuelve el almacén de T; si no existe, lo crea.
    public Almacen<T> De<T>() where T : class
    {
        Type tipo = typeof(T);

        if (!almacenes.TryGetValue(tipo, out IAlmacen almacen))
        {
            almacen = new Almacen<T>();
            almacenes[tipo] = almacen;
        }

        return (Almacen<T>)almacen;
    }

    public void Anadir<T>(int id, T componente) where T : class
    {
        De<T>().Poner(id, componente);
    }

    // Recorre las entidades vivas en su orden de creación
    // y devuelve las que tienen ambos componentes.
    public IEnumerable<(int id, A a, B b)> Consulta<A, B>()
        where A : class
        where B : class
    {
        Almacen<A> almacenA = De<A>();
        Almacen<B> almacenB = De<B>();

        foreach (int id in vivos)
        {
            if (almacenA.Tiene(id) && almacenB.Tiene(id))
            {
                yield return (
                    id,
                    almacenA.Obtener(id),
                    almacenB.Obtener(id));
            }
        }
    }

    // Elimina la entidad de la lista de vivas y de todos los almacenes.
    public void Destruir(int id)
    {
        vivos.Remove(id);

        foreach (IAlmacen almacen in almacenes.Values)
        {
            almacen.Quitar(id);
        }
    }
}

class Program
{
    static void Gravedad(Mundo m)
    {
        foreach ((int id, Velocidad velocidad, Pesado _) in
                 m.Consulta<Velocidad, Pesado>())
        {
            velocidad.Dy -= 2;
        }
    }

    static void Movimiento(Mundo m)
    {
        foreach ((int id, Posicion posicion, Velocidad velocidad) in
                 m.Consulta<Posicion, Velocidad>())
        {
            posicion.X += velocidad.Dx;
            posicion.Y += velocidad.Dy;

            // El suelo está en Y = 0: la entidad no puede caer por debajo.
            if (posicion.Y < 0)
            {
                posicion.Y = 0;
                velocidad.Dy = 0;
            }
        }
    }

    static void Limpieza(Mundo m)
    {
        // Primero recogemos los datos de las entidades que se destruirán.
        // Así no modificamos la lista de vivas mientras Consulta la recorre.
        List<(int id, string nombre)> paraDestruir = new();

        foreach ((int id, Nombre nombre, Posicion posicion) in
                 m.Consulta<Nombre, Posicion>())
        {
            if (posicion.X < 4 && m.De<Enemigo>().Tiene(id))
            {
                paraDestruir.Add((id, nombre.Valor));
            }
        }

        // Una vez terminada la consulta, ya es seguro destruirlas.
        foreach ((int id, string nombre) in paraDestruir)
        {
            Console.WriteLine($"{nombre} destruido");
            m.Destruir(id);
        }
    }

    static void Main()
    {
        Mundo mundo = new();

        // Las entidades se crean en este orden, por lo que también
        // se consultarán e imprimirán en este orden mientras estén vivas.
        int sonic = mundo.Crear();
        mundo.Anadir(sonic, new Nombre("Sonic"));
        mundo.Anadir(sonic, new Posicion(0, 4));
        mundo.Anadir(sonic, new Velocidad(2, 0));
        mundo.Anadir(sonic, new Pesado());

        int badnik = mundo.Crear();
        mundo.Anadir(badnik, new Nombre("Badnik"));
        mundo.Anadir(badnik, new Posicion(7, 0));
        mundo.Anadir(badnik, new Velocidad(-2, 0));
        mundo.Anadir(badnik, new Pesado());
        mundo.Anadir(badnik, new Enemigo());

        int anillo = mundo.Crear();
        mundo.Anadir(anillo, new Nombre("Anillo"));
        mundo.Anadir(anillo, new Posicion(3, 2));

        int plataforma = mundo.Crear();
        mundo.Anadir(plataforma, new Nombre("Plataforma"));
        mundo.Anadir(plataforma, new Posicion(2, 6));
        mundo.Anadir(plataforma, new Velocidad(1, 0));

        // Los sistemas se ejecutan en el orden de esta lista en cada tick.
        var sistemas = new List<Action<Mundo>>
        {
            Gravedad,
            Movimiento,
            Limpieza
        };

        for (int tick = 1; tick <= 4; tick++)
        {
            Console.WriteLine($"tick {tick}");

            foreach (Action<Mundo> sistema in sistemas)
            {
                sistema(mundo);
            }

            foreach ((int id, Nombre nombre, Posicion posicion) in
                     mundo.Consulta<Nombre, Posicion>())
            {
                string linea =
                    $"{nombre.Valor} ({posicion.X},{posicion.Y})";

                if (mundo.De<Velocidad>().Tiene(id))
                {
                    Velocidad velocidad = mundo.De<Velocidad>().Obtener(id);
                    linea += $" v=({velocidad.Dx},{velocidad.Dy})";
                }

                Console.WriteLine(linea);
            }
        }

        Console.WriteLine($"vivos: {mundo.Vivos}");
    }
}