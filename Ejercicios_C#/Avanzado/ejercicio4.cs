using System;
using System.Collections.Generic;

class PokemonCapturado
{
    public string Nombre;

    public PokemonCapturado(string nombre)
    {
        Nombre = nombre;
    }
}

class MedallaObtenida
{
    public string Nombre;

    public MedallaObtenida(string nombre)
    {
        Nombre = nombre;
    }
}

// Representa una suscripción que puede cancelarse.
class Baja : IDisposable
{
    private readonly Action accion;
    private bool hecha;

    public Baja(Action accion)
    {
        this.accion = accion;
    }

    public void Dispose()
    {
        // Solo ejecuta la acción la primera vez que se llama.
        if (hecha)
        {
            return;
        }

        hecha = true;
        accion();
    }
}

class BusEventos : IDisposable
{
    // Cada tipo de evento tiene una lista de manejadores.
    private readonly Dictionary<Type, List<Action<object>>> manejadores = new();

    // Los eventos publicados esperan aquí hasta ser despachados.
    private readonly Queue<object> eventos = new();

    public IDisposable Suscribir<T>(Action<T> manejador)
    {
        Type tipo = typeof(T);

        if (!manejadores.TryGetValue(tipo, out List<Action<object>> lista))
        {
            lista = new List<Action<object>>();
            manejadores[tipo] = lista;
        }

        // Adapta Action<T> para poder guardarlo como Action<object>.
        Action<object> envoltorio = evento => manejador((T)evento);
        lista.Add(envoltorio);

        // Al cancelar la suscripción, quita el manejador e imprime el aviso.
        return new Baja(() =>
        {
            if (manejadores.TryGetValue(tipo, out List<Action<object>> suscritos))
            {
                suscritos.Remove(envoltorio);

                if (suscritos.Count == 0)
                {
                    manejadores.Remove(tipo);
                }
            }

            Console.WriteLine($"[baja {tipo.Name}]");
        });
    }

    public void Publicar(object evento)
    {
        eventos.Enqueue(evento);
    }

    public int Despachar()
    {
        int entregas = 0;

        while (eventos.Count > 0)
        {
            object evento = eventos.Dequeue();
            Type tipo = evento.GetType();

            if (!manejadores.TryGetValue(tipo, out List<Action<object>> lista))
            {
                continue;
            }

            // Se usa una copia para permitir cambios en las suscripciones
            // mientras se ejecutan los manejadores.
            foreach (Action<object> manejador in lista.ToArray())
            {
                manejador(evento);
                entregas++;
            }
        }

        return entregas;
    }

    public void Dispose()
    {
        // Libera las referencias guardadas por el bus.
        manejadores.Clear();
        eventos.Clear();
    }
}

class Program
{
    static void Main()
    {
        BusEventos bus = new BusEventos();
        int pidgeys = 0;
        bool medalla = false;

        IDisposable chat = bus.Suscribir<MedallaObtenida>(
            evento => Console.WriteLine($"[CHAT] Medalla: {evento.Nombre}"));

        using (IDisposable estadisticas =
               bus.Suscribir<PokemonCapturado>(evento =>
               {
                   if (evento.Nombre == "Pidgey")
                   {
                       pidgeys++;
                       Console.WriteLine($"Pidgeys capturados: {pidgeys}");

                       // Al tercer Pidgey se publica una medalla.
                       // Se procesará después de los eventos ya en cola.
                       if (pidgeys == 3 && !medalla)
                       {
                           medalla = true;
                           bus.Publicar(new MedallaObtenida("Ornitologo"));
                       }
                   }
                   else
                   {
                       Console.WriteLine($"Ignorado: {evento.Nombre}");
                   }
               }))
        {
            // Se encolan primero todas estas capturas.
            bus.Publicar(new PokemonCapturado("Pidgey"));
            bus.Publicar(new PokemonCapturado("Pidgey"));
            bus.Publicar(new PokemonCapturado("Rattata"));
            bus.Publicar(new PokemonCapturado("Pidgey"));
            bus.Publicar(new PokemonCapturado("Rattata"));

            int n = bus.Despachar();
            Console.WriteLine($"entregas: {n}");
        }

        // Al salir del using, se elimina la suscripción de estadísticas.
        // Por eso esta captura no tiene un manejador interesado.
        bus.Publicar(new PokemonCapturado("Pidgey"));

        int n2 = bus.Despachar();
        Console.WriteLine($"entregas: {n2}");

        // La segunda llamada no vuelve a ejecutar la baja ni a imprimirla.
        chat.Dispose();
        chat.Dispose();

        bus.Dispose();
    }
}