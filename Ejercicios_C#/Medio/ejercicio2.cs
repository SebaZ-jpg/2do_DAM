using System;
using System.Collections.Generic;

// Una habilidad debe indicar su nombre, su coste de energía
// y cómo afecta al usuario y al objetivo.
interface IHabilidad
{
    string Nombre { get; }
    int Coste { get; }

    void Aplicar(Personaje usuario, Personaje objetivo);
}

class Personaje
{
    public string Nombre { get; }

    // Vida solo puede cambiarse desde dentro de Personaje.
    public int Vida { get; private set; }

    public int VidaMax { get; }

    // La energía también solo puede cambiarse desde dentro de Personaje.
    public int Energia { get; private set; }

    // La lista es privada y de solo lectura: puede modificarse su contenido,
    // pero no reemplazarse por otra lista.
    private readonly List<IHabilidad> habilidades = new List<IHabilidad>();

    public Personaje(string nombre, int vida, int vidaMax, int energia)
    {
        Nombre = nombre;
        Vida = vida;
        VidaMax = vidaMax;
        Energia = energia;
    }

    // Añade una habilidad a la lista de habilidades aprendidas.
    public void Aprender(IHabilidad habilidad)
    {
        habilidades.Add(habilidad);
    }

    // Cura sin superar la vida máxima.
    public void Curar(int cantidad)
    {
        Vida = Math.Min(VidaMax, Vida + cantidad);
    }

    // El daño no puede reducir la vida por debajo de cero.
    public void RecibirDano(int dano)
    {
        Vida = Math.Max(0, Vida - dano);
    }

    public void Usar(int indice, Personaje objetivo)
    {
        // Comprueba que el índice corresponda a una habilidad aprendida.
        if (indice < 0 || indice >= habilidades.Count)
        {
            Console.WriteLine($"{Nombre} no tiene la habilidad {indice}");
            return;
        }

        IHabilidad habilidad = habilidades[indice];

        // Comprueba la energía antes de usar la habilidad.
        if (Energia < habilidad.Coste)
        {
            Console.WriteLine(
                $"{Nombre} no tiene energia para {habilidad.Nombre} " +
                $"({Energia}/{habilidad.Coste})");
            return;
        }

        // Si hay energía suficiente, se descuenta el coste
        // y se aplica la habilidad al objetivo.
        Energia -= habilidad.Coste;
        habilidad.Aplicar(this, objetivo);

        Console.WriteLine(
            $"{Nombre} usa {habilidad.Nombre} sobre {objetivo.Nombre}: " +
            $"{objetivo.Nombre} {objetivo.Vida}/{objetivo.VidaMax} PV");
    }

    public override string ToString()
    {
        return $"{Nombre} {Vida}/{VidaMax} PV, energia {Energia}";
    }
}

class MelodiaSanadora : IHabilidad
{
    public string Nombre => "Melodia sanadora";
    public int Coste => 30;

    public void Aplicar(Personaje usuario, Personaje objetivo)
    {
        // El objetivo recupera 50 PV, hasta su máximo.
        objetivo.Curar(50);
    }
}

class Llamarada : IHabilidad
{
    public string Nombre => "Llamarada";
    public int Coste => 0;

    public void Aplicar(Personaje usuario, Personaje objetivo)
    {
        // La habilidad hace 40 puntos de daño al objetivo.
        objetivo.RecibirDano(40);
    }
}

class Program
{
    static void Main()
    {
        Personaje barbara = new Personaje("Barbara", 80, 80, 60);
        Personaje diluc = new Personaje("Diluc", 40, 120, 0);

        // Cada personaje aprende una habilidad.
        barbara.Aprender(new MelodiaSanadora());
        diluc.Aprender(new Llamarada());

        // Barbara cura a Diluc dos veces. La segunda cura llega
        // hasta VidaMax y no la supera.
        barbara.Usar(0, diluc);
        barbara.Usar(0, diluc);

        // Barbara ya no tiene energía suficiente para una tercera cura.
        barbara.Usar(0, diluc);

        // Barbara solo aprendió la habilidad del índice 0.
        barbara.Usar(3, diluc);

        // Diluc usa su habilidad gratuita para hacer daño a Barbara.
        diluc.Usar(0, barbara);

        // Muestra el estado final de ambos personajes.
        Console.WriteLine(barbara);
        Console.WriteLine(diluc);
    }
}