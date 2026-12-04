using System;

class Program
{
    // Cuenta cuántas celdas del mapa valen el carácter c
    static int Contar(char[][] m, char c)
    {
        int n = 0;
        foreach (char[] fila in m)          // foreach externo: cada fila
        {
            foreach (char celda in fila)    // foreach interno: cada celda de la fila
            {
                if (celda == c)
                {
                    n++;
                }
            }
        }
        return n;
    }

    // Devuelve el carácter en la columna x, fila y; '?' si está fuera del mapa
    static char Leer(char[][] m, int x, int y)
    {
        // Primero se comprueba la fila (y), porque m[y] solo existe si y es válida
        if (y < 0 || y > m.Length - 1)
        {
            return '?';
        }
        // Después la columna (x), usando la longitud de ESA fila
        if (x < 0 || x > m[y].Length - 1)
        {
            return '?';
        }
        return m[y][x]; // OJO: primero la fila (y), luego la columna (x)
    }

    static void Main()
    {
        // 1. El mapa como array de strings (5 filas, 7 columnas)
        string[] filas = { "#O...T#", "..#.O..", "T...#.O", "#.O...#", "..T.O.#" };

        // 2. Conversión a char[][]: cada fila string pasa a char[] con ToCharArray()
        char[][] mapa = new char[filas.Length][];
        for (int i = 0; i < filas.Length; i++)
        {
            mapa[i] = filas[i].ToCharArray();
        }

        // 3. Conteo de oro y trampas
        Console.WriteLine($"Oro: {Contar(mapa, 'O')}");
        Console.WriteLine($"Trampas: {Contar(mapa, 'T')}");

        // 4. Recorrido con índices para conocer x (columna) e y (fila)
        for (int y = 0; y < mapa.Length; y++)             // de arriba abajo
        {
            for (int x = 0; x < mapa[y].Length; x++)      // de izquierda a derecha
            {
                if (mapa[y][x] == 'O')
                {
                    Console.WriteLine($"Oro en ({x},{y})");
                }
            }
        }

        // 5. Lecturas, incluidos los casos límite fuera del mapa
        Console.WriteLine($"(6,2) = {Leer(mapa, 6, 2)}");    // dentro: O
        Console.WriteLine($"(5,0) = {Leer(mapa, 5, 0)}");    // dentro: T
        Console.WriteLine($"(7,1) = {Leer(mapa, 7, 1)}");    // x demasiado grande: ?
        Console.WriteLine($"(3,-1) = {Leer(mapa, 3, -1)}");  // y negativa: ?

        // 6. Recoger todo el oro: cada O pasa a ser suelo (.)
        for (int y = 0; y < mapa.Length; y++)
        {
            for (int x = 0; x < mapa[y].Length; x++)
            {
                if (mapa[y][x] == 'O')
                {
                    mapa[y][x] = '.';
                }
            }
        }

        // 7. Mapa resultante: new string(fila) convierte char[] otra vez en string
        foreach (char[] fila in mapa)
        {
            Console.WriteLine(new string(fila));
        }
        Console.WriteLine($"Oro restante: {Contar(mapa, 'O')}");
    }
}