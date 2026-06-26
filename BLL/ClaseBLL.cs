using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using Entity;

namespace BLL
{
    public class ClaseBLL
    {
        private ClaseDAL claseDAL = new ClaseDAL();

        public List<Clase> Listar()
        {
            return claseDAL.Listar();
        }
    }
}