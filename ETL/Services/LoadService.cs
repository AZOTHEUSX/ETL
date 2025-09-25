using AnalisisVentas.Data;
using AnalisisVentas.Models;

namespace AnalisisVentas.Services
{
    public static class LoadService
    {
        public static void CargarDatos(
            VentasContext db,
            List<Producto> productos,
            List<Cliente> clientes,
            List<Venta> ventas,
            List<Factura> facturas,
            List<Fuente> fuentes)
        {
            db.Productos.AddRange(productos);
            db.Clientes.AddRange(clientes);
            db.Ventas.AddRange(ventas);
            db.Facturas.AddRange(facturas);
            db.Fuentes.AddRange(fuentes);

            db.SaveChanges();
        }
    }
}