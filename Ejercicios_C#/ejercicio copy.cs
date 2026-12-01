using System;
class Program
{
    static int Mitigar(int dano, int armaduraPct)
    {
        return dano - dano * armaduraPct / 100;
    }

    static int Restar(int vida, int dano) { return Math.Max(0, vida - dano); }

    static void Main()
    {
        string heroe = "Arthas", orco = "Grommash";
        int vidaHeroe = 100, vidaOrco = 90, armadura = 20;
        int[] golpesHeroe = { 25, 30, 0, 35, 40 };
        int[] golpesOrco = { 30, 45, 55, 60, 70 };

        for (int i = 0; i < golpesHeroe.Length; i++)
        {
            int turno = i + 1;
            vidaOrco = Restar(vidaOrco, golpesHeroe[i]);
            string accion = golpesHeroe[i] == 0 ? "falla" : "golpea " + golpesHeroe[i];
            string linea = $"Turno {turno}: {heroe} {accion} -> {orco} {vidaOrco} PV";

            if (vidaOrco == 0)
            {
                Console.WriteLine(linea);
                Console.WriteLine($"{orco} ha caido en el turno {turno}");
                break;
            }

            int dano = Mitigar(golpesOrco[i], armadura);
            vidaHeroe = Restar(vidaHeroe, dano);

            Console.WriteLine(linea + $" | {orco} golpea {dano} -> {heroe} {vidaHeroe} PV");

            if (vidaHeroe == 0)
            {
                Console.WriteLine($"{heroe} ha caido en el turno {turno}");
                break;
            }
        }
    }
}