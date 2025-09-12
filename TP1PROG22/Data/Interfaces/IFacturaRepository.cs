using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TP1PROG2.Domain;

namespace TP1PROG2.Data.Interfaces
{
    public interface IFacturaRepository
    {
        List<Factura> GetAll();

        Factura? GetById(int id);

        bool Save(Factura factura);

        bool Delete(int id);
        
    }
}
