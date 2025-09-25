using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
namespace AnalisisVentas.Models
{
    public class Factura
    {
        [Key]
        public int FacturaId { get; set; }
        public int VentaId { get; set; }
        public DateTime FechaEmision { get; set; }
        public string MetodoPago { get; set; }
    }
}
