using Microsoft.VisualBasic;
using System.Data;
using System.Text.RegularExpressions;

namespace Practica_5_Parcial_DESARROLLO_ARQUITECTURA_SOFTWARE
{
    public partial class Form1 : Form
    {


        DataSet ds = new DataSet();
        AlmacenBLL logicaAlmacen = new();

        public Form1()
        {

            InitializeComponent();
            Cargar_DataSet();
            MasterDetail();
        }

        public void Cargar_DataSet()
        {
            ds.Tables.Add(logicaAlmacen.Obtener_Almacen());
        }

        public void MasterDetail()
        {
            try
            {
                Grilla_Almacen.DataSource = null;
                Grilla_Almacen.DataSource = ds;
                Grilla_Almacen.DataMember = "ALMACEN";

                DataTable data = ds.Tables["ALMACEN"];

                if (!ds.Tables["ALMACEN"].Columns.Contains("VALOR_TOTAL"))
                {
                    DataColumn nuevaColumna = new("VALOR_TOTAL", typeof(decimal));
                    ds.Tables["ALMACEN"].Columns.Add(nuevaColumna);
                }
                if (!ds.Tables["ALMACEN"].Columns.Contains("DIAS_EN_ALMACEN"))
                {
                    DataColumn diasAlamacen = new("DIAS_EN_ALMACEN", typeof(int));
                    ds.Tables["ALMACEN"].Columns.Add(diasAlamacen);
                }

                foreach (DataRow fila in data.Rows)
                {
                    if (fila["PRECIO_UNITARIO"] != DBNull.Value)
                    {
                        decimal valortotal = Convert.ToDecimal(fila["PRECIO_UNITARIO"]);
                        decimal cantidad = Convert.ToDecimal(fila["CANTIDAD"]);

                        decimal resultado = valortotal * cantidad;

                        fila["VALOR_TOTAL"] = resultado;

                    }
                    DateTime fecha_vieja = new DateTime(2999, 1, 1);
                    DateTime fecha_ingreso = Convert.ToDateTime(fila["FECHA_INGRESO"]);
                    DateTime fecha_salida = Convert.ToDateTime(fila["FECHA_SALIDA"]);

                    if (fecha_salida == new DateTime(2999, 1, 1))
                    {
                        // El equipo sigue en stock, usamos la fecha actual
                        fecha_salida = DateTime.Now;
                    }

                    int dias = (fecha_salida - fecha_ingreso).Days;
                    fila["DIAS_EN_ALMACEN"] = dias;
                }

            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
        }

        public void Buscar_Repetidos(string codigo )
        {
            foreach( DataGridViewRow fila in Grilla_Almacen.Rows)
            {
                if (fila.Cells["CODIGO"].Value == codigo )
                {
                    throw new Exception($"El codigo {codigo} ya existe");
                }
            }
        }

        private void BTN_AGREGAR_Click(object sender, EventArgs e)
        {
            try
            {
                Regex validar = new(@"^P-\d{3}-");
                string codigo = Interaction.InputBox("Ingrese los tres ultimos digitos");

                string cadena = $"P-" + $"{codigo}";

                if (validar.IsMatch(cadena))
                    throw new Exception("Error, codigo invalido");

                AlmacenBE newAlmacen = new();
                newAlmacen.Codigo = cadena;


            }
            catch(Exception ex )
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }
    }
}
