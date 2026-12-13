using System;
using System.Collections.Generic;

class Program
{
    // Entrar en una montaña cuesta más que entrar en una casilla normal.
    static int Coste(char c)
    {
        return c == '^' ? 4 : 1;
    }

    static List<(int x, int y)> Buscar(
        string[] mapa,
        (int x, int y) inicio,
        (int x, int y) meta,
        Func<int, int, int> h,
        out int expandidos)
    {
        int alto = mapa.Length;
        int ancho = mapa[0].Length;

        // dist[y, x] guarda el menor coste conocido desde el inicio.
        int[,] dist = new int[alto, ancho];
        bool[,] cerrados = new bool[alto, ancho];
        var padres = new Dictionary<(int x, int y), (int x, int y)>();

        for (int y = 0; y < alto; y++)
        {
            for (int x = 0; x < ancho; x++)
            {
                dist[y, x] = int.MaxValue;
            }
        }

        // SortedSet ordena los nodos por f, después por h, x e y.
        var abiertos = new SortedSet<(int f, int h, int x, int y)>();

        int h0 = h(inicio.x, inicio.y);
        dist[inicio.y, inicio.x] = 0;
        abiertos.Add((h0, h0, inicio.x, inicio.y));

        expandidos = 0;

        // Este orden de vecinos hace determinista la selección de caminos equivalentes.
        (int dx, int dy)[] direcciones =
        {
            (0, -1),  // arriba
            (1, 0),   // derecha
            (0, 1),   // abajo
            (-1, 0)   // izquierda
        };

        while (abiertos.Count > 0)
        {
            var actual = abiertos.Min;
            abiertos.Remove(actual);

            int x = actual.x;
            int y = actual.y;

            // Puede haber entradas antiguas del mismo nodo en abiertos.
            if (cerrados[y, x])
            {
                continue;
            }

            cerrados[y, x] = true;
            expandidos++;

            if (x == meta.x && y == meta.y)
            {
                break;
            }

            foreach ((int dx, int dy) in direcciones)
            {
                int nx = x + dx;
                int ny = y + dy;

                // Descarta posiciones fuera del mapa.
                if (nx < 0 || nx >= ancho || ny < 0 || ny >= alto)
                {
                    continue;
                }

                char casilla = mapa[ny][nx];

                // Las paredes no se pueden atravesar.
                if (casilla == '#')
                {
                    continue;
                }

                int ng = dist[y, x] + Coste(casilla);

                // Solo guardamos una ruta si mejora el coste conocido.
                if (ng < dist[ny, nx])
                {
                    dist[ny, nx] = ng;
                    padres[(nx, ny)] = (x, y);

                    int hn = h(nx, ny);
                    abiertos.Add((ng + hn, hn, nx, ny));
                }
            }
        }

        // Si nunca se alcanzó la meta, no hay ruta.
        if (dist[meta.y, meta.x] == int.MaxValue)
        {
            return new List<(int x, int y)>();
        }

        // Reconstruye la ruta desde la meta hasta el inicio.
        var camino = new List<(int x, int y)>();
        var posicion = meta;
        camino.Add(posicion);

        while (posicion != inicio)
        {
            posicion = padres[posicion];
            camino.Add(posicion);
        }

        camino.Reverse();
        return camino;
    }

    static void Ejecutar(
        string titulo,
        string[] mapa,
        (int x, int y) inicio,
        (int x, int y) meta,
        Func<int, int, int> h)
    {
        Console.WriteLine(titulo);

        List<(int x, int y)> camino =
            Buscar(mapa, inicio, meta, h, out int expandidos);

        if (camino.Count == 0)
        {
            Console.WriteLine($"Sin camino expandidos={expandidos}");
            return;
        }

        // El coste incluye cada casilla del camino excepto la inicial.
        int costeTotal = 0;

        for (int i = 1; i < camino.Count; i++)
        {
            var (x, y) = camino[i];
            costeTotal += Coste(mapa[y][x]);
        }

        // Copia el mapa para poder marcar el camino sin alterar el original.
        char[][] copia = new char[mapa.Length][];

        for (int y = 0; y < mapa.Length; y++)
        {
            copia[y] = mapa[y].ToCharArray();
        }

        foreach ((int x, int y) in camino)
        {
            // Conserva los marcadores de inicio/meta y las paredes.
            if (copia[y][x] == '.' || copia[y][x] == '^')
            {
                copia[y][x] = '*';
            }
        }

        foreach (char[] fila in copia)
        {
            Console.WriteLine(new string(fila));
        }

        int pasos = camino.Count - 1;
        Console.WriteLine(
            $"pasos={pasos} coste={costeTotal} expandidos={expandidos}");
    }

    static void Main()
    {
        string[] original =
        {
            "S...#...E",
            ".##.#.##.",
            ".#..^^^..",
            ".#.##.#.#",
            "...^....."
        };

        string[] bloqueado =
        {
            "S...#...E",
            ".##.#.##.",
            ".#..#^^..",
            ".#.##.#.#",
            "...^#...."
        };

        (int x, int y) inicio = (0, 0);
        (int x, int y) meta = (8, 0);

        // Manhattan estima los pasos que faltan hasta la meta.
        Func<int, int, int> manhattan =
            (x, y) => Math.Abs(x - meta.x) + Math.Abs(y - meta.y);

        // Una heurística cero convierte A* en Dijkstra.
        Func<int, int, int> cero = (x, y) => 0;

        Console.WriteLine("-- mapa original --");
        Ejecutar("A* (Manhattan)", original, inicio, meta, manhattan);
        Ejecutar("Dijkstra (h=0)", original, inicio, meta, cero);

        Console.WriteLine("-- mapa bloqueado --");
        Ejecutar("A* (Manhattan)", bloqueado, inicio, meta, manhattan);
        Ejecutar("Dijkstra (h=0)", bloqueado, inicio, meta, cero);
    }
}