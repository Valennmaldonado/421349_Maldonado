using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1PROG2.Domain
{
    public class DetalleFactura
    {
        public int Id { get; set; }

        public Articulo Articulo { get; set; }

        public int Cantidad { get; set; }
    }
}
