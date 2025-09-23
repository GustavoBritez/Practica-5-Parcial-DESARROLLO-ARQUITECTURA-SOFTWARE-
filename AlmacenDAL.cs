using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_5_Parcial_DESARROLLO_ARQUITECTURA_SOFTWARE
{
    public class AlmacenDAL
    {
        private Access acceso = new();


        public DataTable Obtener_Almacen()
        {
            try 
            {
                return acceso.Leer("OBTENER_ALMACEN",null);
            }
            catch( Exception ex )
            {
                throw new ArgumentException(ex.Message);
            }
        }
    }
}
