namespace SupermercadoSimulacion.Modelos;

/// <summary>
/// Representa la relación entre un cliente y los productos que lleva en su compra.
///
/// Nota de diseño: el nombre de la clase se conserva como <c>ClienteProducto</c>
/// porque así lo exige explícitamente el enunciado del caso de estudio. La clase
/// asocia un cliente con su lista de productos y expone los cálculos del costo
/// total y del tiempo total de cobro de la compra.
/// </summary>
public class ClienteProducto
{
    private readonly List<Producto> _productos = new();

    /// <summary>Nombre o identificador del cliente.</summary>
    public string Nombre { get; }

    /// <summary>Productos que el cliente lleva en su compra (solo lectura).</summary>
    public IReadOnlyList<Producto> Productos => _productos;

    /// <summary>
    /// Crea un cliente con su nombre/identificador. Los productos se agregan
    /// posteriormente mediante <see cref="AgregarProducto(Producto)"/>.
    /// </summary>
    public ClienteProducto(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del cliente es obligatorio.", nameof(nombre));

        Nombre = nombre;
    }

    /// <summary>Agrega un producto a la compra del cliente.</summary>
    public void AgregarProducto(Producto producto)
    {
        ArgumentNullException.ThrowIfNull(producto);
        _productos.Add(producto);
    }

    /// <summary>
    /// Calcula el costo total de la compra sumando el precio de todos los productos.
    /// </summary>
    public decimal CalcularTotalCompra() => _productos.Sum(p => p.Precio);

    /// <summary>
    /// Calcula el tiempo total (en segundos) necesario para cobrar la compra
    /// completa, sumando el tiempo de procesamiento de cada producto.
    /// </summary>
    public int CalcularTiempoTotalSegundos() =>
        _productos.Sum(p => p.TiempoProcesamientoSegundos);
}
