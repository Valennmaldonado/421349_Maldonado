using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TP1PROG2.Data.Helpers;
using TP1PROG2.Data.Implementations;
using TP1PROG2.Data.Interfaces;
using TP1PROG2.Domain;

namespace TP1PROG2.Services
{
    internal class FacturaService
    {
        
        private IFacturaRepository _repository;

        public FacturaService()
        {
            _repository = new FacturaRepository();
        }

        public List<Factura> GetFacturas()
        {
            return _repository.GetAll();
        }

        public Factura? GetFacturaById(int id)
        {
            return _repository.GetById(id);
        }

        public bool SaveFactura(Factura factura)
        {
           return _repository.Save(factura);
        }

        public bool DeleteFactura(int id)
        {
            return _repository.Delete(id);
        }

        public bool ExecuteTransaction(Factura factura)
        {
            return DataHelper.GetInstance().ExecuteTransaction(factura);
        }
    }
}
