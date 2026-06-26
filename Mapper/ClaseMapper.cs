using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using System.Data;

namespace Mapper
{
    public class ClaseMapper
    {
        public Clase Mapear(IDataRecord registro)
        {
            Clase clase = new Clase();

            clase.IdClase = Convert.ToInt32(registro["ID_CLASE"]);
            clase.Descripcion = registro["DESCRIPCION"].ToString();

            return clase;
        }
    }
}