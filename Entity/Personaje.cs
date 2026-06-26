using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Personaje
    {
        public int IdPersonaje { get; set; }
        public Clase Clase { get; set; }
        public string Nombre { get; set; }
        public int Nivel { get; set; }
        public int PuntosVida { get; set; }
        public int Fuerza { get; set; }
        public int Agilidad { get; set; }
        public DateTime FechaCreacion { get; set; }

        public Personaje()
        {
            Clase = new Clase();
            FechaCreacion = DateTime.Now;
        }

        public Personaje(int idPersonaje, Clase clase, string nombre, int nivel, int puntosVida, int fuerza, int agilidad, DateTime fechaCreacion)
        {
            IdPersonaje = idPersonaje;
            Clase = clase;
            Nombre = nombre;
            Nivel = nivel;
            PuntosVida = puntosVida;
            Fuerza = fuerza;
            Agilidad = agilidad;
            FechaCreacion = fechaCreacion;
        }
    }
}