using System;
using System.Collections.Generic;
using System.Text;

namespace AnalisisVentas.Data
{
    public static class DbInitializer
    {
        public static void Initialize(VentasContext context)
        {
            context.Database.EnsureCreated();
        }
    }
}
