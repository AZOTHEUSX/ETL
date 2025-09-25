using AnalisisVentas.Models;
using CsvHelper.Configuration;

namespace AnalisisVentas.Mappings
{
    public class OrdenMap : ClassMap<Orden>
    {
        public OrdenMap()
        {
            Map(o => o.factura_id).Name("factura_id");
            Map(o => o.venta_id).Name("venta_id");
            Map(o => o.fecha_emision).Name("fecha_emision");
        }
    }
}
