using AnalisisVentas.Data;
using AnalisisVentas.Models;
using AnalisisVentas.Services;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        using var db = new VentasContext();
        Console.WriteLine("Verificando conexión con la base de datos...");
        if (db.Database.CanConnect())
        {
            Console.WriteLine(" Conectado correctamente a la base de datos AnalisisVentas.\n");
        }
        else
        {
            Console.WriteLine(" No se pudo conectar a la base de datos. Revisa tu cadena de conexión.");
            return;
        }

        try
        {
            Console.WriteLine(" Iniciando proceso ETL...\n");

            string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CsvFiles");

            var clientes = CsvService.LeerCsv<Cliente>(Path.Combine(basePath, "customers.csv"));
            var productos = CsvService.LeerCsv<Producto>(Path.Combine(basePath, "products.csv"));
            var ordenes = CsvService.LeerCsv<Orden>(Path.Combine(basePath, "orders.csv"));
            var detalles = CsvService.LeerCsv<OrdenDetalle>(Path.Combine(basePath, "order_details.csv"));

            Console.WriteLine(" Archivos CSV leídos correctamente.");
            var products = new List<Producto>();
            foreach (var product in productos) {

                product.producto_id = 0;
                product.fuente_id = 1;
                products.Add(product);
               
            }

            db.Productos.AddRange(products);
            db.SaveChanges();

            var ventas = new List<Venta>();
            foreach (var det in detalles)
            {
                var orden = ordenes.FirstOrDefault(o => o.factura_id == det.venta_id);
                if (orden != null)
                {
                    var venta = new Venta
                    {
                        venta_id = det.venta_id,
                        factura_id = orden.factura_id,
                        producto_id = det.producto_id,
                        cantidad = det.cantidad,
                        total = det.total,
                        fecha_venta = orden.fecha_emision
                    };
                    ventas.Add(venta);
                }
            }

            db.Ventas.AddRange(ventas);
            db.SaveChanges();

            var cliente = new List<Cliente>();
            foreach(var cust in clientes){
                if (cliente != null)
                {
                    var cliente_new = new Cliente
                    {
                        cliente_id =cust.cliente_id,
                        first_name = cust.first_name,
                        last_name = cust.last_name,
                        email = cust.email,
                        phone= cust.phone,
                        city = cust.city,
                        country = cust.country
                    };
                    cliente.Add(cliente_new);
                }
            }
            db.Clientes.AddRange(clientes);
            db.SaveChanges();

            var facturas = ordenes.Select(o => new Factura
            {
                FacturaId = o.factura_id,
                VentaId = ventas.FirstOrDefault(v => v.factura_id == o.venta_id)?.venta_id ?? 0,
                FechaEmision = o.fecha_emision,
                MetodoPago = o.status_product
            }).ToList();

            db.Facturas.AddRange(facturas);
            db.SaveChanges();

            foreach (var p in productos)
            {
                p.fuente_id = 1;
            }

            var fuentes = new List<Fuente>
            {
                new Fuente { FuenteId = 1, NombreFuente = "CSV Local", TipoFuente = "Archivo" }
            };

            Console.WriteLine(" Datos transformados (ventas, facturas y fuente asignada).");

            LoadService.CargarDatos(db, productos, cliente, ventas, facturas, fuentes);

            Console.WriteLine(" Datos cargados en la base de datos.");
            Console.WriteLine("\n Resumen de registros cargados:");
            Console.WriteLine($"Productos: {db.Productos.Count()}");
            Console.WriteLine($"Clientes: {db.Clientes.Count()}");
            Console.WriteLine($"Ventas: {db.Ventas.Count()}");
            Console.WriteLine($"Facturas: {db.Facturas.Count()}");
            Console.WriteLine($"Fuentes: {db.Fuentes.Count()}");

            Console.WriteLine("\n ETL finalizado con éxito.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error durante el proceso ETL:");
            Console.WriteLine(ex.Message);
        }
    }
}
