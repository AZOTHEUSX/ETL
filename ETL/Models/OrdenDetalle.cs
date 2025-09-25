using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
namespace AnalisisVentas.Models
{
    public class OrdenDetalle
    {
        [Key]
        public int venta_id { get; set; }
        public int producto_id { get; set; }
        public int cantidad { get; set; }
        public decimal total { get; set; }
    }
}

