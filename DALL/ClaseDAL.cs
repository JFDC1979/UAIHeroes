using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using System.Data.SqlClient;
using Mapper;


namespace DAL
{
    public class ClaseDAL : ConexionDAL
    {
        private ClaseMapper claseMapper = new ClaseMapper();

        public List<Clase> Listar()
        {
            List<Clase> clases = new List<Clase>();

            string query = "SELECT ID_CLASE, DESCRIPCION FROM Clase ORDER BY DESCRIPCION";

            using (SqlConnection conexion = ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    conexion.Open();

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Clase clase = claseMapper.Mapear(reader);
                            clases.Add(clase);
                        }
                    }
                }
            }

            return clases;
        }
    }
}