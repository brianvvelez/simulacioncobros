namespace SupermercadoSimulacion.Modelos;

/// <summary>
/// Representa un producto individual que forma parte de la compra de un cliente.
/// Cada producto conoce su precio y el tiempo que le toma a la cajera registrarlo
/// (escanearlo, pesarlo, etc.). Ese tiempo es el que se usa para simular el cobro
/// mediante hilos.
/// </summary>
public class Producto
{
    /// <summary>Nombre descriptivo del producto.</summary>
    public string Nombre { get; }

    /// <summary>Precio unitario del producto (en pesos colombianos).</summary>
    public decimal Precio { get; }

    /// <summary>
    /// Tiempo, en segundos, que tarda la cajera en procesar este producto.
    /// </summary>
    public int TiempoProcesamientoSegundos { get; }

    /// <summary>
    /// Crea un nuevo producto validando que los datos sean coherentes.
    /// </summary>
    /// <param name="nombre">Nombre del producto. No puede ser vacío.</param>
    /// <param name="precio">Precio del producto. No puede ser negativo.</param>
    /// <param name="tiempoProcesamientoSegundos">
    /// Segundos que tarda la cajera en registrar el producto. Debe ser mayor a cero.
    /// </param>
    public Producto(string nombre, decimal precio, int tiempoProcesamientoSegundos)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del producto es obligatorio.", nameof(nombre));

        if (precio < 0)
            throw new ArgumentOutOfRangeException(nameof(precio),
                "El precio del producto no puede ser negativo.");

        if (tiempoProcesamientoSegundos <= 0)
            throw new ArgumentOutOfRangeException(nameof(tiempoProcesamientoSegundos),
                "El tiempo de procesamiento debe ser mayor a cero.");

        Nombre = nombre;
        Precio = precio;
        TiempoProcesamientoSegundos = tiempoProcesamientoSegundos;
    }
}
