using AnalisisVentas.Models;
using CsvHelper.Configuration;

namespace AnalisisVentas.Mappings
{
    public class ClienteMap : ClassMap<Cliente>
    {
        public ClienteMap()
        {
            Map(c => c.cliente_id).Name("cliente_id");
            Map(c => c.first_name).Name("first_name");
            Map(c => c.last_name).Name("last_name");
            Map(c => c.email).Name("email");
            Map(c => c.phone).Name("phone");
            Map(c => c.city).Name("city");
            Map(c => c.country).Name("country");
        }
    }
}