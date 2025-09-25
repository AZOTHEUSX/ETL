using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
namespace AnalisisVentas.Models
{
    public class Fuente
    {
        [Key]
        public int FuenteId { get; set; }
        public string NombreFuente { get; set; }
        public string TipoFuente { get; set; }
    }
}
