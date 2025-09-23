using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_5_Parcial_DESARROLLO_ARQUITECTURA_SOFTWARE
{
    public class AlmacenBLL
    {
        private AlmacenDAL mapper = new();
        public DataTable Obtener_Almacen()
        {
            DataTable newdata = mapper.Obtener_Almacen();
            newdata.TableName = "ALMACEN";
            return newdata;
        }
    }
}
