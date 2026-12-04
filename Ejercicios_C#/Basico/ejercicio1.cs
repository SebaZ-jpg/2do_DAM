using System;

class Program
{
    static int Mitigar(int dano, int armaduraPct)
    {
        return dano - dano * armaduraPct / 100; // división entera
    }

    static int Restar(int vida, int dano)
    {
        return Math.Max(0, vida - dano); // la vida nunca es negativa
    }

    static void Main()
    {
        string heroe = "Reinhardt";
        string enemigo = "Reaper";
        int vidaHeroe = 110;
        int vidaEnemigo = 80;
        int armadura = 30; // solo protege a Reinhardt

        int[] golpesHeroe = { 20, 0, 30, 25, 40 };
        int[] golpesEnemigo = { 20, 50, 33, 45, 60 };

        for (int i = 0; i < 5; i++)
        {
            int turno = i + 1;

            // 1. Reinhardt golpea primero
            int golpe = golpesHeroe[i];
            vidaEnemigo = Restar(vidaEnemigo, golpe);

            // 2. Acción y línea base
            string accion = golpe == 0 ? "falla" : $"golpea {golpe}";
            string linea = $"Turno {turno}: {heroe} {accion} -> {enemigo} {vidaEnemigo} PV";

            // 3. Si Reaper cae, línea sola + mensaje y fin
            if (vidaEnemigo == 0)
            {
                Console.WriteLine(linea);
                Console.WriteLine($"{enemigo} ha caido en el turno {turno}");
                break;
            }

            // 4. Reaper golpea (con armadura)
            int danoReaper = Mitigar(golpesEnemigo[i], armadura);
            vidaHeroe = Restar(vidaHeroe, danoReaper);
            Console.WriteLine($"{linea} | {enemigo} golpea {danoReaper} -> {heroe} {vidaHeroe} PV");

            // 5. Si Reinhardt cae, mensaje y fin
            if (vidaHeroe == 0)
            {
                Console.WriteLine($"{heroe} ha caido en el turno {turno}");
                break;
            }
        }
    }
}