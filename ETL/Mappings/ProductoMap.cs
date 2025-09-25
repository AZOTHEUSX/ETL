using AnalisisVentas.Models;
using CsvHelper.Configuration;

namespace AnalisisVentas.Mappings
{
    public class ProductoMap : ClassMap<Producto>
    {
        public ProductoMap()
        {
            Map(p => p.producto_id).Name("producto_id");
            Map(p => p.nombre).Name("nombre");
            Map(p => p.categoria).Name("categoria");
            Map(p => p.precio).Name("precio");
            Map(p => p.stock).Name("stock");
            Map(p => p.fuente_id).Ignore();
        }
    }
}
