using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Coneccion
{
    public abstract class ConeccionSQL
    {
        private readonly string connectionString;
        public ConeccionSQL()
        {
            connectionString = "Server=GWNR71517\\SERVERUNI;DataBase=sisUsuarioFactura;" +
                "integrated security = true";
        }

        protected SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
