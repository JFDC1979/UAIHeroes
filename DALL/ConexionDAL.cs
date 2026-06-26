using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace DAL
{
    public class ConexionDAL
    {
        protected string connectionString;

        public ConexionDAL()
        {
            connectionString = ConfigurationManager
                .ConnectionStrings["UAIHeroesConnection"]
                .ConnectionString;
        }

        protected SqlConnection ObtenerConexion()
        {
            return new SqlConnection(connectionString);
        }
    }
}