using AnalisisVentas.Models;
using CsvHelper.Configuration;

namespace AnalisisVentas.Mappings
{
    public class OrdenDetalleMap : ClassMap<OrdenDetalle>
    {
        public OrdenDetalleMap()
        {
            Map(d => d.venta_id).Name("venta_id");
            Map(d => d.producto_id).Name("producto_id");
            Map(d => d.cantidad).Name("cantidad");
            Map(d => d.total).Name("total");
        }
    }
}