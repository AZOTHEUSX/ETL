using AnalisisVentas.Models;

namespace AnalisisVentas.Services
{
    public static class TransformService
    {
        public static void CalcularTotales(List<Venta> ventas)
        {
            foreach (var v in ventas)
            {
                v.total = v.cantidad * v.total;
            }
        }
    }
}