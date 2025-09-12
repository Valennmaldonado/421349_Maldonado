using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1PROG2.Domain
{
    public class Factura
    {
        public int Numero { get; set; }

        public DateTime Fecha { get; set; }

        public FormaDePago FormaDePago { get; set; }

        public string Cliente { get; set; }

        public List<DetalleFactura> DetalleFacturas { get; set; }
    }
}
