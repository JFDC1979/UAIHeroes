using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Entity;
using Mapper;

namespace DAL
{
    public class PersonajeDAL : ConexionDAL
    {
        private PersonajeMapper personajeMapper = new PersonajeMapper();

        public List<Personaje> Listar()
        {
            List<Personaje> personajes = new List<Personaje>();

            string query = @"
                SELECT 
                    P.ID_PERSONAJE,
                    P.NOMBRE,
                    P.NIVEL,
                    P.PUNTOS_VIDA,
                    P.FUERZA,
                    P.AGILIDAD,
                    P.FECHA_CREACION,
                    C.ID_CLASE,
                    C.DESCRIPCION
                FROM Personaje P
                INNER JOIN Clase C ON P.ID_CLASE = C.ID_CLASE
                ORDER BY P.ID_PERSONAJE DESC";

            using (SqlConnection conexion = ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    conexion.Open();

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Personaje personaje = personajeMapper.Mapear(reader);
                            personajes.Add(personaje);
                        }
                    }
                }
            }

            return personajes;
        }

        public Personaje GetById(int idPersonaje)
        {
            Personaje personaje = null;

            string query = @"
                SELECT 
                    P.ID_PERSONAJE,
                    P.NOMBRE,
                    P.NIVEL,
                    P.PUNTOS_VIDA,
                    P.FUERZA,
                    P.AGILIDAD,
                    P.FECHA_CREACION,
                    C.ID_CLASE,
                    C.DESCRIPCION
                FROM Personaje P
                INNER JOIN Clase C ON P.ID_CLASE = C.ID_CLASE
                WHERE P.ID_PERSONAJE = @ID_PERSONAJE";

            using (SqlConnection conexion = ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@ID_PERSONAJE", idPersonaje);

                    conexion.Open();

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            personaje = personajeMapper.Mapear(reader);
                        }
                    }
                }
            }

            return personaje;
        }

        public void Insertar(Personaje personaje)
        {
            string query = @"
                INSERT INTO Personaje
                (
                    ID_CLASE,
                    NOMBRE,
                    NIVEL,
                    PUNTOS_VIDA,
                    FUERZA,
                    AGILIDAD,
                    FECHA_CREACION
                )
                VALUES
                (
                    @ID_CLASE,
                    @NOMBRE,
                    @NIVEL,
                    @PUNTOS_VIDA,
                    @FUERZA,
                    @AGILIDAD,
                    GETDATE()
                )";

            using (SqlConnection conexion = ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@ID_CLASE", personaje.Clase.IdClase);
                    comando.Parameters.AddWithValue("@NOMBRE", personaje.Nombre);
                    comando.Parameters.AddWithValue("@NIVEL", personaje.Nivel);
                    comando.Parameters.AddWithValue("@PUNTOS_VIDA", personaje.PuntosVida);
                    comando.Parameters.AddWithValue("@FUERZA", personaje.Fuerza);
                    comando.Parameters.AddWithValue("@AGILIDAD", personaje.Agilidad);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int idPersonaje)
        {
            string query = "DELETE FROM Personaje WHERE ID_PERSONAJE = @ID_PERSONAJE";

            using (SqlConnection conexion = ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@ID_PERSONAJE", idPersonaje);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void ModificarNivel(int idPersonaje, int nuevoNivel)
        {
            string query = @"
                UPDATE Personaje
                SET NIVEL = @NIVEL
                WHERE ID_PERSONAJE = @ID_PERSONAJE";

            using (SqlConnection conexion = ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@ID_PERSONAJE", idPersonaje);
                    comando.Parameters.AddWithValue("@NIVEL", nuevoNivel);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}