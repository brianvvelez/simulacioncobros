## 1. Descripción

Aplicación de consola que simula el proceso de cobro en las cajas de un
supermercado. El sistema procesa varias compras en paralelo: varias **cajeras**
(cada una en su propio hilo) toman **clientes** de una cola compartida y cobran
sus **productos**, calculando el tiempo de cada compra y el tiempo total.

## 2. Arquitectura

El proyecto sigue una separación por responsabilidades:

```
SupermercadoSimulacion/
├── Program.cs                  -> Punto de entrada: arma los datos y lanza la simulación
├── Modelos/
│   ├── Producto.cs             -> Producto (nombre, precio, tiempo de procesamiento)
│   ├── ClienteProducto.cs      -> Cliente + sus productos; calcula total y tiempo
│   └── Cajera.cs               -> Cajera; corre en un hilo y atiende la cola
└── Servicios/
    ├── SimuladorCobro.cs       -> Orquesta los hilos y reporta resultados
    └── FormatoMoneda.cs        -> Formato de moneda (COP)
```

### Clases solicitadas por el caso de estudio

| Clase             | Responsabilidad |
|-------------------|-----------------|
| `Producto`        | Representa un artículo: nombre, precio y el tiempo (s) que tarda la cajera en registrarlo. Valida sus datos en el constructor. |
| `ClienteProducto` | Asocia un cliente con la lista de productos que lleva. Calcula el costo total y el tiempo total de cobro de la compra. (El nombre se conserva tal cual lo pide el enunciado.) |
| `Cajera`          | Se ejecuta en su propio hilo. Toma clientes de la cola compartida y procesa cada producto simulando el tiempo de escaneo. |

## 3. Modelo de concurrencia

- Los clientes se colocan en una `ConcurrentQueue<ClienteProducto>` **compartida**
  y **segura para concurrencia**.
- Cada cajera es un `Thread` independiente que ejecuta su método `Trabajar()`.
- `TryDequeue` es atómico: dos cajeras **nunca** toman al mismo cliente, y no se
  necesitan bloqueos sobre la cola.
- El tiempo de escaneo de cada producto se simula con `Thread.Sleep`. Durante esa
  espera **no** se bloquea la consola, de modo que las demás cajeras trabajan en
  paralelo (concurrencia real).
- La escritura en consola se sincroniza con un `lock` muy breve para que la
  salida de varias cajeras no se entrelace.
- `SimuladorCobro` arranca todos los hilos (`Start`) y espera a que terminen
  (`Join`) antes de mostrar el resumen.
- Un `Stopwatch` mide la duración real para evidenciar la ganancia de la
  concurrencia frente al trabajo total secuencial.

> El parámetro `factorVelocidadMs` de `SimuladorCobro` controla qué tan rápido
> corre la simulación (milisegundos reales por cada segundo simulado).

## 4. Requisitos cubiertos

1. ✅ Creación de múltiples cajeras y clientes simultáneos.
2. ✅ Simula el cobro y calcula el tiempo necesario para cada compra.
3. ✅ Muestra el tiempo total de cobro de todas las compras.
4. ✅ Muestra los productos comprados, el costo de cada uno y el tiempo en
   procesar cada producto.

## 5. Cómo compilar y ejecutar

Requiere el **SDK de .NET 8** instalado.

```bash
cd SupermercadoSimulacion
dotnet run -c Release
```

Para cambiar el escenario, edita las constantes en `Program.cs`:

- `numeroClientes` — cantidad de clientes en fila.
- `numeroCajeras` — cantidad de cajeras (hilos) simultáneas.
- `factorVelocidadMs` — velocidad de la simulación.

## 6. Ejemplo de salida (resumen)

```
Detalle por cajera:
   Cajera 1   -> 3 cliente(s), 26 s de cobro acumulado.
   Cajera 2   -> 3 cliente(s), 27 s de cobro acumulado.
   Cajera 3   -> 2 cliente(s), 17 s de cobro acumulado.
--------------------------------------------------------------
Clientes atendidos          : 8
Recaudo total               : $ 375.500
Tiempo total de cobro       : 70 segundos (suma de todas las compras)
Tiempo real con 3 cajeras  : 23.3 segundos aprox. (en paralelo)
```

El tiempo total de cobro (70 s) corresponde a la suma de todas las compras;
gracias a la concurrencia, repartido entre 3 cajeras el tiempo real de
atención baja a ~23 s.
