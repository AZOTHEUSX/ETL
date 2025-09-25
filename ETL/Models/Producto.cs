using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
namespace AnalisisVentas.Models
{
    public class Producto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int producto_id { get; set; }   
        public string nombre { get; set; } 
        public string categoria { get; set; }   
        public decimal precio { get; set; }      
        public int stock { get; set; }          
        public int fuente_id { get; set; }
    }
}
