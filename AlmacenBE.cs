using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_5_Parcial_DESARROLLO_ARQUITECTURA_SOFTWARE
{
    public class AlmacenBE
    {
        private string codigo;
        private string nombre;
        private DateTime fecha_obtenido;
        private DateTime fecha_vencimiento;
        private int cantidad;
        private decimal precio;

        public string Codigo { get { return codigo; } set { codigo = value; } }    
        public string Nombre { get { return nombre; } set { nombre = value; } }
        public DateTime Fecha_Ingreso { get { return fecha_obtenido; } set { fecha_obtenido = value; } }
        public DateTime Fecha_Salida { get => this.fecha_vencimiento; set => this.fecha_vencimiento = value; }
        public int Cantidad { get => this.cantidad; set { this.cantidad = value; } }
        public decimal Precio_Unitario { get => this.precio; set { this.precio = value; } }
    }
}
