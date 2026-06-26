using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using Entity;
using System.Transactions;

namespace BLL
{
    public class PersonajeBLL
    {
        private PersonajeDAL personajeDAL = new PersonajeDAL();

        public List<Personaje> Listar()
        {
            return personajeDAL.Listar();
        }

        // hago validaciones para el ingreso de datos
        public Personaje GetById(int idPersonaje)
        {
            if (idPersonaje <= 0)
            {
                throw new Exception("El ID del personaje debe ser mayor a 0");
            }

            return personajeDAL.GetById(idPersonaje);
        }

        public void Insertar(Personaje personaje)
        {
            ValidarPersonaje(personaje);
            personajeDAL.Insertar(personaje);
        }

        // metodo para validar borrador
        public void ValidarParaBorrador(Personaje personaje)
        {
            ValidarPersonaje(personaje);
        }

        // agrego el metodo para que la transaccion se haga en la capa de acceso a datos
        public void InsertarBorrador(List<Personaje> personajes)
        {
            if (personajes == null || personajes.Count == 0)
            {
                throw new Exception("No hay personajes en borrador para guardar");
            }

            foreach (Personaje personaje in personajes)
            {
                ValidarPersonaje(personaje);
            }

            using (TransactionScope scope = new TransactionScope())
            {
                foreach (Personaje personaje in personajes)
                {
                    personajeDAL.Insertar(personaje);
                }

                scope.Complete();
            }
        }

        // valido que no este vacio y que sea valid
        public void Eliminar(int idPersonaje)
        {
            if (idPersonaje <= 0)
            {
                throw new Exception("Ingresar un ID de personaje valido");
            }

            Personaje personajeExistente = personajeDAL.GetById(idPersonaje);

            if (personajeExistente == null)
            {
                throw new Exception("No existe ninguno con este ID");
            }

            personajeDAL.Eliminar(idPersonaje);
        }

        // valido ID que sea correcto
        public void ModificarNivel(int idPersonaje, int nuevoNivel)
        {
            if (idPersonaje <= 0)
            {
                throw new Exception("Ingresar un ID de personaje valido");
            }

            ValidarNivel(nuevoNivel);

            Personaje personajeExistente = personajeDAL.GetById(idPersonaje);

            if (personajeExistente == null)
            {
                throw new Exception("No existe ninguno con este ID");
            }

            personajeDAL.ModificarNivel(idPersonaje, nuevoNivel);
        }

        private void ValidarPersonaje(Personaje personaje)
        {
            if (personaje == null)
            {
                throw new Exception("No puede ser nulo");
            }

            if (personaje.Clase == null || personaje.Clase.IdClase <= 0)
            {
                throw new Exception("Seleccionar clase valida");
            }

            if (string.IsNullOrWhiteSpace(personaje.Nombre))
            {
                throw new Exception("No puede estar vacio el nombre");
            }

            if (personaje.Nombre.Trim().Length <= 3)
            {
                throw new Exception("De contener mas de 3 caracteres");
            }

            // valido valores de los campos

            ValidarNivel(personaje.Nivel);

            if (personaje.PuntosVida < 10)
            {
                throw new Exception("Los puntos no pueden ser menos de 10");
            }

            if (personaje.PuntosVida > 5000)
            {
                throw new Exception("Los puntos no pueden ser mayores de 5000");
            }

            if (personaje.Fuerza < 1 || personaje.Fuerza > 100)
            {
                throw new Exception("La fuerza debe ser entre 1 y 100");
            }

            if (personaje.Agilidad < 1 || personaje.Agilidad > 100)
            {
                throw new Exception("La agilidad debe ser entre 1 y 100");
            }
        }

        private void ValidarNivel(int nivel)
        {
            if (nivel < 1)
            {
                throw new Exception("El minimo es 1");
            }

            if (nivel > 100)
            {
                throw new Exception("El maximo es 100");
            }
        }
    }
}
