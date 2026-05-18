using System.Text;
using SupermercadoSimulacion.Modelos;
using SupermercadoSimulacion.Servicios;

// =====================================================================
//  Punto de entrada de la aplicación.
//  Arma los datos de ejemplo (catálogo, clientes y compras) y lanza la
//  simulación de cobro concurrente.
// =====================================================================

Console.OutputEncoding = Encoding.UTF8;

// --- Catálogo base de productos del supermercado ---
// (Nombre, Precio en COP, Tiempo de procesamiento en segundos)
var catalogo = new (string Nombre, decimal Precio, int Tiempo)[]
{
    ("Arroz 1 kg",            4_200m,  2),
    ("Leche entera 1 L",      3_800m,  1),
    ("Pan tajado",            5_500m,  1),
    ("Huevos x12",           12_500m,  2),
    ("Aceite 1 L",           14_900m,  2),
    ("Pollo entero",         18_900m,  4),
    ("Detergente 2 kg",      21_500m,  3),
    ("Manzanas (bolsa)",      9_800m,  3),
    ("Café 500 g",           16_800m,  2),
    ("Gaseosa 2.5 L",         7_600m,  1),
    ("Atún (lata)",           4_900m,  1),
    ("Papel higiénico x12",  23_900m,  3),
};

// --- Generación de clientes con compras aleatorias ---
// Se usa una semilla fija para que los resultados sean reproducibles.
var aleatorio = new Random(2024);
const int numeroClientes = 8;
var clientes = new List<ClienteProducto>();

for (int i = 1; i <= numeroClientes; i++)
{
    var cliente = new ClienteProducto($"Cliente {i}");
    int cantidadProductos = aleatorio.Next(3, 8); // entre 3 y 7 productos

    for (int j = 0; j < cantidadProductos; j++)
    {
        var item = catalogo[aleatorio.Next(catalogo.Length)];
        cliente.AgregarProducto(new Producto(item.Nombre, item.Precio, item.Tiempo));
    }

    clientes.Add(cliente);
}

// --- Ejecución de la simulación ---
const int numeroCajeras = 3;

var simulador = new SimuladorCobro(factorVelocidadMs: 60);
simulador.Ejecutar(clientes, numeroCajeras);
