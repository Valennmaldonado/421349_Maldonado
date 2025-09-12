using System.Net.Http.Headers;
using TP1PROG2.Domain;
using TP1PROG2.Services;
namespace TP1PROG2
{
    internal class Program
    {
        static void Main(string[] args)
        {
        //se instancia el service de factura
        FacturaService oService = new FacturaService();

            //obtenemos todas las facturas - getall
            Console.WriteLine("Listado de facturas");
            try
            {
               List<Factura> f = oService.GetFacturas();
                if (f.Count > 0)
                {
                    foreach (Factura factura in f)
                    {
                        Console.WriteLine($"Numero: {factura.Numero} - Fecha: {factura.Fecha} - Forma de Pago: {factura.FormaDePago} - Cliente: {factura.Cliente}");
                    }
                }
                else
                {
                    Console.WriteLine("No se encontraron facturas.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocurrió un error al obtener el listado de facturas: {ex.Message}");
            }

            //obtenemos una factura por id - getbyid
            Console.WriteLine("\nObtener factura por ID");
            Console.Write("Ingrese el número de factura: ");

            int facturaId = int.Parse(Console.ReadLine()!);
            Factura? fac= oService.GetFacturaById(facturaId);

            if(fac != null)
            {
                Console.WriteLine($"Numero: {fac.Numero} - Fecha: {fac.Fecha} - Forma de Pago: {fac.FormaDePago} - Cliente: {fac.Cliente}");
            }
            else
            {
                Console.WriteLine("Factura no encontrada con ese id.");
            }

            //Eliminar una factura - delete
            Console.WriteLine("\nEliminar factura por ID");
          Console.Write("Ingrese el número de factura a eliminar: ");

            int facturaIdToDelete = int.Parse(Console.ReadLine()!);
            bool isDeleted = oService.DeleteFactura(facturaIdToDelete);
            if (isDeleted)
            {
                Console.WriteLine("Factura eliminada exitosamente.");
            }
            else
            {
                Console.WriteLine("No se pudo eliminar la factura. Verifique el ID.");
            }

            //Crear una nueva factura - save
            Console.WriteLine("\nCrear nueva factura");

            Factura nuevaFactura= new Factura();

            //Pedimos los datos de la nueva factura
            Console.Write("Ingrese la fecha (yyyy-MM-dd): ");
            nuevaFactura.Fecha = DateTime.Parse(Console.ReadLine()!);

            Console.Write("Ingrese el nombre del cliente: ");
            nuevaFactura.Cliente = Console.ReadLine()!;

            Console.Write("Ingrese el ID de la forma de pago[1=EFECTIVO, 2= TARJETA, 3=TRANSFERENCIA]: ");

            int idFormaPago = int.Parse(Console.ReadLine()!);

            nuevaFactura.FormaDePago = new FormaDePago()
            {
                Id = idFormaPago
            };

            //se llama al service para guardar la nueva factura
            bool isSaved = oService.SaveFactura(nuevaFactura);
            if(isSaved)
            {
                Console.WriteLine("Se ha creado la factura con éxito.");
            }
            else
            {
                Console.WriteLine("No se pudo guardar la factura.");
            }

            Console.ReadLine();
        }
    }
}
