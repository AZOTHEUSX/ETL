using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
namespace AnalisisVentas.Models
{
    public class Venta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int venta_id { get; set; }
        public int factura_id { get; set; }
        public int producto_id { get; set; }
        public int cantidad { get; set; }
        public decimal total { get; set; }
        public DateTime fecha_venta { get; set; }
    }
}
