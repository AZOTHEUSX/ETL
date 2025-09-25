using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
namespace AnalisisVentas.Models
{
    public class Orden
    {
        [Key]
        public int factura_id { get; set; }
        public int venta_id { get; set; }
        public DateTime fecha_emision { get; set; }
        public string status_product { get; set; }
    }
}

