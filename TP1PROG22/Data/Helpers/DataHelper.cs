using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TP1PROG2.Domain;

namespace TP1PROG2.Data.Helpers
{
    public class DataHelper
    {
        private static DataHelper _instance;
        private SqlConnection _connection;
        private static string cadena = "Data Source=DESKTOP-48S9T3O;Initial Catalog=peq_neg;Integrated Security=True;";

        private DataHelper()
        {
            _connection = new SqlConnection(cadena);
        }
        public static DataHelper GetInstance()
        {
            if (_instance == null)
            {
                _instance = new DataHelper();
            }
            return _instance;
        }

        public DataTable ExecuteSPQuery(string sp, List<SpParameter>? param = null)
        {
            DataTable dt = new DataTable();
            try
            {
               
                _connection.Open();
                var cmd = new SqlCommand(sp, _connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = sp;

              
                if (param != null)
                {
                    foreach (SpParameter p in param)
                    {
                        cmd.Parameters.AddWithValue(p.Name, p.Valor);
                    }
                }

                dt.Load(cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {
                
                throw ex;
                dt = null;
            }
            finally
            {
              
                _connection.Close();
            }

            return dt;
        }

        // Método para ejecutar SPs con operaciones DML
        public bool ExecuteSpDml(string sp, List<SpParameter>? param = null)
        {
            bool result;
            try
            {
                
                _connection.Open();
                var cmd = new SqlCommand(sp, _connection);
                cmd.CommandType = CommandType.StoredProcedure;

               
                if (param != null)
                {
                    foreach (SpParameter p in param)
                    {
                        cmd.Parameters.AddWithValue(p.Name, p.Valor);
                    }
                }

                int affectedRows = cmd.ExecuteNonQuery();

                result = affectedRows > 0;
            }
            catch (SqlException ex)
            {
               
                result = false;
            }
            finally
            {
               
                _connection.Close();
            }

            return result;
        }

       
        public bool ExecuteTransaction(Factura Factura)
        {
            _connection.Open();
   
            SqlTransaction transaction = _connection.BeginTransaction();
            var cmd = new SqlCommand("sp_insertar_factura", _connection, transaction);
            cmd.CommandType = CommandType.StoredProcedure;
           
            int idFactura = 1;

            // Agregamos los parámetros
            cmd.Parameters.AddWithValue("@idFactura",idFactura); 
            cmd.Parameters.AddWithValue("@fecha", Factura.Fecha);
            cmd.Parameters.AddWithValue("@cliente", Factura.Cliente);
            cmd.Parameters.AddWithValue("@idFormaPago", Factura.FormaDePago);

            int affectedRows = cmd.ExecuteNonQuery();
            if (affectedRows <= 0)
            {
             
                transaction.Rollback();
                return false;
            }
            else
            {

                foreach (DetalleFactura d in Factura.DetalleFacturas)
                {
                 
                    SqlCommand cmdDetalle = new SqlCommand("sp_insertar_detalle", _connection, transaction);
                    cmdDetalle.CommandType = CommandType.StoredProcedure;

              
                    cmdDetalle.Parameters.AddWithValue("@nroFactura", d.Id);
                    cmdDetalle.Parameters.AddWithValue("@idArticulo", d.Articulo);
                    cmdDetalle.Parameters.AddWithValue("@cantidad", d.Cantidad);
      
                    int affectedRowsDetalle = cmdDetalle.ExecuteNonQuery();

                   
                    if (affectedRowsDetalle <= 0)
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
                transaction.Commit();
                return true;
            }
        }

    }
}
