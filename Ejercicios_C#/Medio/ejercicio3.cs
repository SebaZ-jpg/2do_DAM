using System;

// Enumera los estados posibles del gólem.
enum Estado
{
    Dormido,
    Despierto,
    Carga,
    Embiste,
    Exhausto
}

class Golem
{
    // El gólem empieza dormido. Solo Golem puede cambiar su estado.
    public Estado Actual { get; private set; } = Estado.Dormido;

    // Cuenta las actualizaciones consecutivas que el gólem pasa cargando.
    private int contador = 0;

    public void Actualizar(int distancia)
    {
        switch (Actual)
        {
            case Estado.Dormido:
                // Si algo se acerca a 10 unidades o menos, despierta.
                if (distancia <= 10)
                    Actual = Estado.Despierto;
                break;

            case Estado.Despierto:
                // Si se aleja, vuelve a dormirse.
                if (distancia > 10)
                {
                    Actual = Estado.Dormido;
                }
                // Si está muy cerca, empieza a cargar desde cero.
                else if (distancia <= 4)
                {
                    Actual = Estado.Carga;
                    contador = 0;
                }
                break;

            case Estado.Carga:
                // Si se aleja durante la carga, esta se cancela.
                if (distancia > 4)
                {
                    Actual = Estado.Despierto;
                    contador = 0;
                }
                else
                {
                    // Cada actualización cercana suma un turno de carga.
                    contador++;

                    // Al llegar a tres turnos, prepara la embestida.
                    if (contador >= 3)
                        Actual = Estado.Embiste;
                }
                break;

            case Estado.Embiste:
                // La embestida dura un turno y luego queda exhausto.
                Actual = Estado.Exhausto;
                break;

            case Estado.Exhausto:
                // No hace nada: permanece exhausto.
                break;
        }
    }
}

class Program
{
    static void Main()
    {
        int[] distancias = { 15, 11, 9, 6, 4, 4, 7, 3, 3, 3, 2, 0, 0 };
        Golem golem = new Golem();

        for (int i = 0; i < distancias.Length; i++)
        {
            // Guardamos el estado antes de actualizar para poder compararlo.
            Estado antes = golem.Actual;

            golem.Actualizar(distancias[i]);

            // Si el estado cambió, mostramos ambos; si no, solo el actual.
            if (antes == golem.Actual)
            {
                Console.WriteLine(
                    $"t{i + 1} d={distancias[i]}: {golem.Actual}");
            }
            else
            {
                Console.WriteLine(
                    $"t{i + 1} d={distancias[i]}: {antes} -> {golem.Actual}");
            }

            // La embestida se anuncia justo después de mostrar la transición.
            if (golem.Actual == Estado.Embiste)
            {
                Console.WriteLine("  EMBESTIDA");
            }
        }
    }
}