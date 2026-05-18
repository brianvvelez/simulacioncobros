using System.Globalization;

namespace SupermercadoSimulacion.Servicios;

/// <summary>
/// Utilidad para formatear valores monetarios en pesos colombianos (COP).
/// Si el entorno de ejecución no tiene instalada la cultura "es-CO",
/// se construye un formato de respaldo equivalente.
/// </summary>
public static class FormatoMoneda
{
    private static readonly CultureInfo Cultura = ObtenerCultura();

    /// <summary>Devuelve el valor formateado como moneda, sin decimales.</summary>
    public static string Formatear(decimal valor) => valor.ToString("C0", Cultura);

    private static CultureInfo ObtenerCultura()
    {
        try
        {
            return CultureInfo.GetCultureInfo("es-CO");
        }
        catch (CultureNotFoundException)
        {
            var ci = (CultureInfo)CultureInfo.InvariantCulture.Clone();
            ci.NumberFormat.CurrencySymbol = "$";
            ci.NumberFormat.CurrencyGroupSeparator = ".";
            ci.NumberFormat.CurrencyDecimalSeparator = ",";
            return ci;
        }
    }
}
