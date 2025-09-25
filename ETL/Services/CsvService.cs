using AnalisisVentas.Models;
using AnalisisVentas.Mappings;
using CsvHelper;
using System.Globalization;

namespace AnalisisVentas.Services
{
    public static class CsvService
    {
        public static List<T> LeerCsv<T>(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            if (typeof(T) == typeof(Cliente))
                csv.Context.RegisterClassMap<ClienteMap>();
            if (typeof(T) == typeof(Producto))
                csv.Context.RegisterClassMap<ProductoMap>();
            if (typeof(T) == typeof(Orden))
                csv.Context.RegisterClassMap<OrdenMap>();
            if (typeof(T) == typeof(OrdenDetalle))
                csv.Context.RegisterClassMap<OrdenDetalleMap>();
            return csv.GetRecords<T>().ToList();
        }
    }
}

