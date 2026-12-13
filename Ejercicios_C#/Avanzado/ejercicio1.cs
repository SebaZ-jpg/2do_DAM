using System;

class Lcg
{
    // Estado interno del generador pseudoaleatorio.
    private uint s;

    public Lcg(uint semilla)
    {
        s = semilla;
    }

    public uint Siguiente()
    {
        // unchecked permite que la multiplicación y la suma
        // desborden uint siguiendo la secuencia del enunciado.
        unchecked
        {
            s = s * 1103515245u + 12345u;
            return (s >> 16) & 0x7FFF;
        }
    }

    public int Rango(int lo, int hi)
    {
        // El módulo convierte el valor generado en uno del intervalo [lo, hi].
        return lo + (int)(Siguiente() % (uint)(hi - lo + 1));
    }
}

class Program
{
    const int TickMs = 25;
    const int MaxTicks = 30;

    static void Main()
    {
        Lcg generador = new Lcg(42);

        int jefe = 150;
        int jugador = 140;

        // Los tiempos de frame se repiten cíclicamente: 40, 60, 90, 40...
        int[] frames = { 40, 60, 90 };
        int indiceFrame = 0;

        bool fase2 = false;
        int tick = 0;
        int acumulador = 0;
        int realMs = 0;

        int proxJugador = 2;
        int proxJefe = 5;

        // Se simula mientras ambos sigan en pie y no se exceda el máximo.
        while (jefe > 0 && jugador > 0 && tick < MaxTicks)
        {
            int frame = frames[indiceFrame];
            indiceFrame = (indiceFrame + 1) % frames.Length;

            acumulador += frame;
            realMs += frame;

            // Un frame puede contener varios ticks de 25 ms.
            while (acumulador >= TickMs &&
                   jefe > 0 &&
                   jugador > 0 &&
                   tick < MaxTicks)
            {
                tick++;

                // El Cazador actúa cuando llega su próximo tick.
                if (tick == proxJugador)
                {
                    int dano = 15 + generador.Rango(0, 7);

                    // Esta llamada debe ir después de calcular el daño.
                    bool critico = generador.Rango(1, 100) <= 25;

                    if (critico)
                    {
                        dano *= 2;
                    }

                    jefe = Math.Max(0, jefe - dano);
                    proxJugador = tick + 3;

                    string sufijo = critico ? " CRIT" : "";
                    Console.WriteLine(
                        $"t{tick} Cazador golpea {dano}{sufijo} -> Rathalos {jefe}");

                    // Si el jefe cae, no ataca ni se procesa el cambio de fase.
                    if (jefe == 0)
                    {
                        break;
                    }

                    // La fase de furia empieza al llegar a 75 PV o menos.
                    if (!fase2 && jefe <= 75)
                    {
                        fase2 = true;
                        Console.WriteLine("Rathalos entra en furia");
                    }
                }

                // Si sigue vivo, Rathalos puede atacar en este mismo tick.
                if (tick == proxJefe)
                {
                    int dano = 20 + generador.Rango(0, 4);

                    if (fase2)
                    {
                        dano += 8;
                    }

                    jugador = Math.Max(0, jugador - dano);
                    proxJefe = tick + (fase2 ? 4 : 5);

                    Console.WriteLine(
                        $"t{tick} Rathalos golpea {dano} -> Cazador {jugador}");
                }

                acumulador -= TickMs;
            }
        }

        string resultado;

        if (jefe == 0)
        {
            resultado = "Rathalos derrotado";
        }
        else if (jugador == 0)
        {
            resultado = "Cazador ha caido";
        }
        else
        {
            resultado = "Combate sin resolver";
        }

        Console.WriteLine($"{resultado} en {tick} ticks, {realMs} ms de frames");
    }
}