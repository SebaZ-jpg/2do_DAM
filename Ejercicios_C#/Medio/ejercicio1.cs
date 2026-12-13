using System;
using System.Collections.Generic;

abstract class Pokemon
{
    // El nombre se asigna al crear el Pokémon y no se puede cambiar después.
    public string Nombre { get; }

    // Vida puede consultarse desde fuera, pero solo esta clase y sus subclases la modifican.
    public int Vida { get; protected set; }

    // El constructor es protected para que solo las subclases puedan crear Pokémon.
    protected Pokemon(string nombre, int vida)
    {
        Nombre = nombre;
        Vida = vida;
    }

    // Un Pokémon está vivo mientras tenga más de 0 puntos de vida.
    public bool EstaVivo => Vida > 0;

    // Cada subclase debe definir cuánto daño causa al atacar.
    public abstract int Ataque();

    // Reduce la vida sin permitir que baje de cero.
    public virtual void RecibirDano(int dano)
    {
        Vida = Math.Max(0, Vida - dano);
    }

    // Devuelve una descripción con el nombre, el tipo concreto y la vida.
    public override string ToString()
    {
        return $"{Nombre} ({GetType().Name}) {Vida} PV";
    }
}

class Roca : Pokemon
{
    // La defensa reduce el daño recibido. Se mantiene privada porque solo se usa aquí.
    private int defensa;

    public Roca(string nombre, int vida, int defensa)
        : base(nombre, vida)
    {
        this.defensa = defensa;
    }

    // Los Pokémon de tipo Roca siempre hacen 25 puntos de daño.
    public override int Ataque()
    {
        return 25;
    }

    // Aplica la defensa, pero el daño recibido nunca puede ser menor que 1.
    public override void RecibirDano(int dano)
    {
        base.RecibirDano(Math.Max(1, dano - defensa));
    }
}

class Electrico : Pokemon
{
    private int carga;

    public Electrico(string nombre, int vida, int carga)
        : base(nombre, vida)
    {
        this.carga = carga;
    }

    public override int Ataque()
    {
        // Si hay al menos 10 puntos de carga, hace un ataque potente
        // y consume 10 puntos.
        if (carga >= 10)
        {
            carga -= 10;
            return 40;
        }

        // Sin carga suficiente, hace un ataque débil y no cambia la carga.
        return 4;
    }
}

sealed class Salvaje : Pokemon
{
    public Salvaje(string nombre, int vida)
        : base(nombre, vida)
    {
    }

    // El Pokémon salvaje siempre causa 14 puntos de daño.
    public override int Ataque()
    {
        return 14;
    }
}

class Program
{
    static void Main()
    {
        // La lista está declarada como Pokemon, así que puede contener
        // objetos de distintas subclases.
        List<Pokemon> equipo = new List<Pokemon>
        {
            new Roca("Onix", 120, 6),
            new Electrico("Pikachu", 60, 25)
        };

        Pokemon salvaje = new Salvaje("Snorlax", 160);

        // Se juegan como máximo 10 rondas.
        for (int ronda = 1; ronda <= 10; ronda++)
        {
            // Cada miembro del equipo ataca en el orden de la lista.
            foreach (Pokemon miembro in equipo)
            {
                // Los Pokémon derrotados no pueden atacar.
                if (!miembro.EstaVivo)
                    continue;

                int golpe = miembro.Ataque();
                salvaje.RecibirDano(golpe);

                Console.WriteLine(
                    $"R{ronda} {miembro.Nombre} ataca {golpe} -> " +
                    $"{salvaje.Nombre} {salvaje.Vida} PV");

                // Si el salvaje cae, se muestran los supervivientes
                // y el programa termina inmediatamente.
                if (!salvaje.EstaVivo)
                {
                    Console.WriteLine(
                        $"{salvaje.Nombre} ha muerto en la ronda {ronda}");
                    Console.WriteLine("Supervivientes:");

                    foreach (Pokemon pokemon in equipo)
                    {
                        if (pokemon.EstaVivo)
                        {
                            Console.WriteLine($"  {pokemon}");
                        }
                    }

                    return;
                }
            }

            // Elige el primer miembro vivo del equipo.
            Pokemon? objetivo = equipo.Find(p => p.EstaVivo);

            // Si no queda ninguno, termina el combate.
            if (objetivo == null)
            {
                Console.WriteLine("Los pokemon han caido");
                return;
            }

            // Si sigue vivo, el salvaje ataca al primer Pokémon vivo.
            int golpeSalvaje = salvaje.Ataque();
            objetivo.RecibirDano(golpeSalvaje);

            Console.WriteLine(
                $"R{ronda} {salvaje.Nombre} ataca {golpeSalvaje} -> " +
                $"{objetivo.Nombre} {objetivo.Vida} PV");
        }
    }
}