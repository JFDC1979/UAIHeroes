using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Clase
    {
        public int IdClase { get; set; }
        public string Descripcion { get; set; }

        public Clase()
        {
        }

        public Clase(int idClase, string descripcion)
        {
            IdClase = idClase;
            Descripcion = descripcion;
        }

        public override string ToString()
        {
            return Descripcion;
        }
    }
}