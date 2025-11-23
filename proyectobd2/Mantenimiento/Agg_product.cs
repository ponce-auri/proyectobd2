using proyectobd2.clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace proyectobd2.Mantenimiento
{
    public partial class Agg_product : Form
    {
        public Agg_product()
        {
            InitializeComponent();
        }

        private void Agg_product_Load(object sender, EventArgs e)
        {
            Conector cn = new Conector();
            dataGridView1.DataSource = cn.CargarEstructura("Producto");

            // Permitir escribir en el DGV
            dataGridView1.AllowUserToAddRows = true;
            dataGridView1.ReadOnly = false;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Tomamos la primera fila del DataGridView
                DataGridViewRow fila = dataGridView1.Rows[0];

                // Validar que la fila no esté vacía
                if (fila.IsNewRow ||
                    fila.Cells["ProductoID"].Value == null ||
                    fila.Cells["ProductoID"].Value.ToString() == "")
                {
                    MessageBox.Show("Debe ingresar al menos el ID del producto para actualizar.");
                    return;
                }

                Conector cn = new Conector();

                // Crear parámetros con los valores ingresados en la fila
                List<SqlParameter> parametros = new List<SqlParameter>()
        {
            new SqlParameter("@productoid", int.Parse(fila.Cells["ProductoID"].Value.ToString())),
            new SqlParameter("@nombre", fila.Cells["Nombre"].Value?.ToString() ?? ""),
            new SqlParameter("@tipo", fila.Cells["TipoProducto"].Value?.ToString() ?? ""),
            new SqlParameter("@preciocosto", decimal.Parse(fila.Cells["PrecioCosto"].Value.ToString())),
            new SqlParameter("@precioventa", decimal.Parse(fila.Cells["PrecioVenta"].Value.ToString())),
            new SqlParameter("@fecha", DateTime.Parse(fila.Cells["FechaVencimiento"].Value.ToString())),
            new SqlParameter("@stockminimo", int.Parse(fila.Cells["StockMinimo"].Value.ToString()))
        };

                // Ejecutar SP para actualizar
                cn.EjecutarSPNonQuery("spUpdateProducto", parametros);

                MessageBox.Show("Producto actualizado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            try
            {
                if (dataGridView1.Rows.Count == 0) return;

                // OBTENER LA PRIMERA FILA LLENA
                DataGridViewRow fila = dataGridView1.Rows[0];

                // Validar que no sea fila vacía
                if (fila.IsNewRow)
                {
                    MessageBox.Show("No hay datos para guardar.");
                    return;
                }

                Conector cn = new Conector();

                List<SqlParameter> parametros = new List<SqlParameter>()
    {
        new SqlParameter("@clienteid", int.Parse(fila.Cells["ClienteID"].Value.ToString())),
        new SqlParameter("@nombre", fila.Cells["Nombre"].Value.ToString()),
        new SqlParameter("@tipo", fila.Cells["TipoCliente"].Value.ToString()),
        new SqlParameter("@telefono", fila.Cells["Telefono"].Value.ToString()),
        new SqlParameter("@correo", fila.Cells["Correo"].Value.ToString()),
        new SqlParameter("@credito", decimal.Parse(fila.Cells["LimiteCredito"].Value.ToString())),
        new SqlParameter("@saldo", decimal.Parse(fila.Cells["Saldo"].Value.ToString()))
    };

                cn.EjecutarSPNonQuery("spInsertCliente", parametros);

                MessageBox.Show("Cliente guardado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }
    }
}
