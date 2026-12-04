using System;

class Program
{
    // Límite del campo: las coordenadas válidas van de -2 a 2 en ambos ejes
    const int Limite = 2;

    // Mueve a Cherki según la orden. ref permite modificar x e y del llamador
    static void Mover(char orden, ref int x, ref int y)
    {
        // Se trabaja sobre copias: solo se aplican si el movimiento es válido
        int nx = x;
        int ny = y;

        switch (orden)
        {
            case 'N':
                ny++;               // norte: sube una fila
                break;
            case 'S':
                ny--;               // sur: baja una fila
                break;
            case 'E':
                nx++;               // este: una columna a la derecha
                break;
            case 'W':
                nx--;               // oeste: una columna a la izquierda
                break;
            default:
                // Letra desconocida: se avisa y se sale sin tocar x ni y
                Console.WriteLine($"{orden} -> comando invalido");
                return;
        }

        // Comprobación del límite sobre la posición NUEVA (nx, ny)
        if (Math.Abs(nx) > Limite || Math.Abs(ny) > Limite)
        {
            // Se imprime la posición ACTUAL (x, y), porque el movimiento no se aplica
            Console.WriteLine($"{orden} -> bloqueado en ({x},{y})");
            return;
        }

        // Movimiento válido: ahora sí se actualizan x e y (por eso ref)
        x = nx;
        y = ny;
        Console.WriteLine($"{orden} -> ({x},{y})");
    }

    // Distancia Manhattan: suma de las diferencias absolutas en cada eje
    static int Manhattan(int x1, int y1, int x2, int y2)
    {
        return Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
    }

    static void Main()
    {
        // 1. Posición inicial
        int x = 0, y = 0;

        // Secuencia de órdenes que recibe Cherki
        string ordenes = "EEENNNWWWWWSQ";

        // 2. Un string se puede recorrer con foreach: o es cada char
        foreach (char o in ordenes)
        {
            Mover(o, ref x, ref y); // ref obligatorio también en la llamada
        }

        // 3. Resultado final; la portería está en (2,-2)
        Console.WriteLine($"Posicion final: ({x},{y})");
        Console.WriteLine($"Distancia Manhattan a (2,-2): {Manhattan(x, y, 2, -2)}");
    }
}