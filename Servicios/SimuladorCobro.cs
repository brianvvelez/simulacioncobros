using System.Collections.Concurrent;
using System.Diagnostics;
using SupermercadoSimulacion.Modelos;

namespace SupermercadoSimulacion.Servicios;

/// <summary>
/// Orquesta la simulación del proceso de cobro del supermercado.
///
/// Coloca todos los clientes en una cola compartida y lanza varias
/// <see cref="Cajera"/> (cada una en su propio hilo) que los atienden en
/// paralelo. Al final mide y reporta:
/// <list type="bullet">
///   <item>El tiempo de cobro de cada compra.</item>
///   <item>El tiempo total de cobro de todas las compras (trabajo total).</item>
///   <item>El tiempo real transcurrido gracias a la concurrencia.</item>
/// </list>
/// </summary>
public class SimuladorCobro
{
    private readonly int _factorVelocidadMs;

    /// <param name="factorVelocidadMs">
    /// Milisegundos reales que representan 1 segundo simulado de cobro.
    /// Permite acelerar la simulación (ej. 60 = la simulación corre ~16x
    /// más rápido que el tiempo real).
    /// </param>
    public SimuladorCobro(int factorVelocidadMs = 60)
    {
        if (factorVelocidadMs <= 0)
            throw new ArgumentOutOfRangeException(nameof(factorVelocidadMs),
                "El factor de velocidad debe ser mayor a cero.");

        _factorVelocidadMs = factorVelocidadMs;
    }

    /// <summary>
    /// Ejecuta la simulación completa de cobro.
    /// </summary>
    /// <param name="clientes">Clientes a atender.</param>
    /// <param name="numeroCajeras">Cantidad de cajeras (hilos) simultáneas.</param>
    public void Ejecutar(IReadOnlyList<ClienteProducto> clientes, int numeroCajeras)
    {
        ArgumentNullException.ThrowIfNull(clientes);

        if (numeroCajeras <= 0)
            throw new ArgumentOutOfRangeException(nameof(numeroCajeras),
                "Debe haber al menos una cajera.");

        var cola = new ConcurrentQueue<ClienteProducto>(clientes);
        var bloqueoConsola = new object();
        var cajeras = new List<Cajera>();
        var hilos = new List<Thread>();

        ImprimirEncabezado(clientes, numeroCajeras);

        var cronometro = Stopwatch.StartNew();

        // Se crea una cajera por hilo. Todas comparten la misma cola de clientes.
        for (int i = 1; i <= numeroCajeras; i++)
        {
            var cajera = new Cajera($"Cajera {i}", cola, _factorVelocidadMs, bloqueoConsola);
            cajeras.Add(cajera);

            var hilo = new Thread(cajera.Trabajar)
            {
                Name = cajera.Nombre,
                IsBackground = false
            };
            hilos.Add(hilo);
        }

        foreach (Thread hilo in hilos) hilo.Start();   // Arrancan en paralelo.
        foreach (Thread hilo in hilos) hilo.Join();    // Se espera a que todas terminen.

        cronometro.Stop();

        ImprimirResumen(clientes, cajeras, cronometro.Elapsed);
    }

    private static void ImprimirEncabezado(
        IReadOnlyList<ClienteProducto> clientes, int numeroCajeras)
    {
        Console.WriteLine(new string('#', 62));
        Console.WriteLine("#  SIMULACIÓN DE COBRO EN UN SUPERMERCADO");
        Console.WriteLine("#  IUDigital de Antioquia - Concurrencia e hilos (.NET / C#)");
        Console.WriteLine(new string('#', 62));
        Console.WriteLine($"Clientes en fila : {clientes.Count}");
        Console.WriteLine($"Cajeras activas  : {numeroCajeras}");
        Console.WriteLine("Las cajeras atienden en paralelo a los clientes de la cola...");
        Console.WriteLine(new string('-', 62));
    }

    private static void ImprimirResumen(
        IReadOnlyList<ClienteProducto> clientes,
        IReadOnlyList<Cajera> cajeras,
        TimeSpan tiempoRealTranscurrido)
    {
        // "Tiempo total de cobro para todas las compras": es la suma del tiempo
        // de cobro de cada compra. Equivale al tiempo que tomaría si una sola
        // cajera atendiera todo de forma secuencial.
        int tiempoTotalSecuencial = clientes.Sum(c => c.CalcularTiempoTotalSegundos());
        decimal recaudoTotal = clientes.Sum(c => c.CalcularTotalCompra());

        Console.WriteLine();
        Console.WriteLine(new string('#', 62));
        Console.WriteLine("#  RESUMEN DE LA SIMULACIÓN");
        Console.WriteLine(new string('#', 62));

        Console.WriteLine("Detalle por cajera:");
        foreach (Cajera cajera in cajeras)
        {
            Console.WriteLine(
                $"   {cajera.Nombre,-10} -> {cajera.ClientesAtendidos} cliente(s), " +
                $"{cajera.TiempoTotalTrabajadoSegundos} s de cobro acumulado.");
        }

        Console.WriteLine(new string('-', 62));
        Console.WriteLine($"Clientes atendidos          : {clientes.Count}");
        Console.WriteLine($"Recaudo total               : {FormatoMoneda.Formatear(recaudoTotal)}");
        Console.WriteLine(
            $"Tiempo total de cobro       : {tiempoTotalSecuencial} segundos " +
            "(suma de todas las compras)");
        Console.WriteLine(
            $"Tiempo real con {cajeras.Count} cajeras  : " +
            $"{tiempoTotalSecuencial / (double)cajeras.Count:F1} segundos aprox. (en paralelo)");
        Console.WriteLine(
            $"Duración real del programa  : {tiempoRealTranscurrido.TotalSeconds:F2} segundos");
        Console.WriteLine(new string('#', 62));
        Console.WriteLine(
            "Gracias a la concurrencia, el trabajo se reparte entre las cajeras");
        Console.WriteLine(
            "y el tiempo real de atención es mucho menor que el tiempo total.");
        Console.WriteLine(new string('#', 62));
    }
}
