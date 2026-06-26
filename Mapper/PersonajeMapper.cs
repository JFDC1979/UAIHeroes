using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Entity;

namespace Mapper
{
    public class PersonajeMapper
    {
        private ClaseMapper claseMapper = new ClaseMapper();

        public Personaje Mapear(IDataRecord registro)
        {
            Personaje personaje = new Personaje();

            personaje.IdPersonaje = Convert.ToInt32(registro["ID_PERSONAJE"]);
            personaje.Nombre = registro["NOMBRE"].ToString();
            personaje.Nivel = Convert.ToInt32(registro["NIVEL"]);
            personaje.PuntosVida = Convert.ToInt32(registro["PUNTOS_VIDA"]);
            personaje.Fuerza = Convert.ToInt32(registro["FUERZA"]);
            personaje.Agilidad = Convert.ToInt32(registro["AGILIDAD"]);
            personaje.FechaCreacion = Convert.ToDateTime(registro["FECHA_CREACION"]);

            personaje.Clase = claseMapper.Mapear(registro);

            return personaje;
        }
    }
}
