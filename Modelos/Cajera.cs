using System.Collections.Concurrent;
using System.Text;
using SupermercadoSimulacion.Servicios;

namespace SupermercadoSimulacion.Modelos;

/// <summary>
/// Representa una cajera del supermercado.
///
/// Cada cajera se ejecuta en su propio hilo y toma clientes de una
/// <see cref="ConcurrentQueue{T}"/> compartida (segura para concurrencia) hasta
/// que no queden más clientes por atender. Varias cajeras pueden estar cobrando
/// al mismo tiempo, lo que demuestra el uso de concurrencia e hilos.
/// </summary>
public class Cajera
{
    private readonly ConcurrentQueue<ClienteProducto> _colaClientes;
    private readonly int _factorVelocidadMs;
    private readonly object _bloqueoConsola;

    /// <summary>Nombre identificador de la cajera (ej. "Cajera 1").</summary>
    public string Nombre { get; }

    /// <summary>Cantidad de clientes que la cajera alcanzó a atender.</summary>
    public int ClientesAtendidos { get; private set; }

    /// <summary>
    /// Tiempo simulado total (en segundos) que la cajera estuvo cobrando.
    /// </summary>
    public int TiempoTotalTrabajadoSegundos { get; private set; }

    /// <param name="nombre">Identificador de la cajera.</param>
    /// <param name="colaClientes">Cola compartida de clientes por atender.</param>
    /// <param name="factorVelocidadMs">
    /// Milisegundos reales que representan 1 segundo simulado de cobro.
    /// </param>
    /// <param name="bloqueoConsola">
    /// Objeto de sincronización compartido para que la salida por consola de
    /// varias cajeras no se entrelace.
    /// </param>
    public Cajera(
        string nombre,
        ConcurrentQueue<ClienteProducto> colaClientes,
        int factorVelocidadMs,
        object bloqueoConsola)
    {
        Nombre = nombre;
        _colaClientes = colaClientes;
        _factorVelocidadMs = factorVelocidadMs;
        _bloqueoConsola = bloqueoConsola;
    }

    /// <summary>
    /// Bucle principal de trabajo de la cajera y punto de entrada de su hilo.
    /// Mientras existan clientes en la cola compartida, los va atendiendo uno
    /// por uno. <c>TryDequeue</c> es atómico, por lo que dos cajeras nunca
    /// tomarán al mismo cliente.
    /// </summary>
    public void Trabajar()
    {
        while (_colaClientes.TryDequeue(out ClienteProducto? cliente))
        {
            AtenderCliente(cliente);
        }
    }

    /// <summary>
    /// Procesa la compra de un cliente producto por producto, simulando el
    /// tiempo de escaneo de cada artículo, y al final imprime el recibo de
    /// forma atómica.
    /// </summary>
    private void AtenderCliente(ClienteProducto cliente)
    {
        AnunciarInicio(cliente);

        var recibo = new StringBuilder();
        recibo.AppendLine();
        recibo.AppendLine($"  ===== Recibo de {cliente.Nombre}  (atendido por {Nombre}) =====");

        int tiempoAcumulado = 0;

        foreach (Producto producto in cliente.Productos)
        {
            // Se simula el tiempo real de escaneo/registro del producto.
            // IMPORTANTE: la consola NO se mantiene bloqueada durante la espera,
            // de modo que las demás cajeras puedan trabajar en paralelo. Aquí
            // está el corazón de la concurrencia.
            Thread.Sleep(producto.TiempoProcesamientoSegundos * _factorVelocidadMs);
            tiempoAcumulado += producto.TiempoProcesamientoSegundos;

            recibo.AppendLine(
                $"   - {producto.Nombre,-22} " +
                $"{FormatoMoneda.Formatear(producto.Precio),12}   " +
                $"(procesado en {producto.TiempoProcesamientoSegundos} s)");
        }

        recibo.AppendLine("   " + new string('-', 55));
        recibo.AppendLine(
            $"   TOTAL COMPRA:    {FormatoMoneda.Formatear(cliente.CalcularTotalCompra()),15}");
        recibo.AppendLine(
            $"   TIEMPO DE COBRO: {tiempoAcumulado} segundos");
        recibo.AppendLine("  " + new string('=', 58));

        // Estos contadores solo los modifica el hilo dueño de esta cajera,
        // por lo que no requieren sincronización adicional.
        ClientesAtendidos++;
        TiempoTotalTrabajadoSegundos += tiempoAcumulado;

        ImprimirAtomico(recibo.ToString());
    }

    private void AnunciarInicio(ClienteProducto cliente)
    {
        ImprimirAtomico(
            $">> {Nombre} comienza a atender a {cliente.Nombre} " +
            $"({cliente.Productos.Count} producto(s)).");
    }

    /// <summary>
    /// Escribe en consola de forma sincronizada (<c>lock</c>) para que la salida
    /// de varias cajeras concurrentes no se mezcle en la misma línea. Es un
    /// bloqueo muy breve: solo cubre la escritura, nunca la simulación de tiempo.
    /// </summary>
    private void ImprimirAtomico(string texto)
    {
        lock (_bloqueoConsola)
        {
            Console.WriteLine(texto);
        }
    }
}
