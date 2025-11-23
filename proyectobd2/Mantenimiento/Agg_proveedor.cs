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
using proyectobd2.clases;

namespace proyectobd2.Mantenimiento
{
    public partial class Agg_proveedor : Form
    {
        public Agg_proveedor()
        {
            InitializeComponent();
        }

        private void Agg_proveedor_Load(object sender, EventArgs e)
        {
            Conector cn = new Conector();
            dataGridView1.DataSource = cn.CargarEstructura("Proveedor");

            dataGridView1.AllowUserToAddRows = true;
            dataGridView1.ReadOnly = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.Rows.Count == 0) return;

                // OBTENER LA PRIMERA FILA LLENA (puedes recorrer más si quieres)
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
            new SqlParameter("@proveedorid", int.Parse(fila.Cells["proveedoridid"].Value.ToString())),
            new SqlParameter("@nombre", fila.Cells["Nombre"].Value.ToString()),
            new SqlParameter("@telefono", decimal.Parse(fila.Cells["telefono"].Value.ToString())),
            new SqlParameter("@correo", decimal.Parse(fila.Cells["correo"].Value.ToString())),
            new SqlParameter("@credito", decimal.Parse(fila.Cells["credito"].Value.ToString())),
            new SqlParameter("@saldo", decimal.Parse(fila.Cells["saldo"].Value.ToString()))
        };

                cn.EjecutarSPNonQuery("spInsertProveedor", parametros);

                MessageBox.Show("Producto guardado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Tomamos la primera fila del DataGridView
                DataGridViewRow fila = dataGridView1.Rows[0];

                // Validar que la fila no esté vacía
                if (fila.IsNewRow ||
                    fila.Cells["Clienteid"].Value == null ||
                    fila.Cells["Clienteid"].Value.ToString() == "")
                {
                    MessageBox.Show("Debe ingresar al menos el ID del producto para actualizar.");
                    return;
                }

                Conector cn = new Conector();

                // Crear parámetros con los valores ingresados en la fila
                List<SqlParameter> parametros = new List<SqlParameter>()
        {
            new SqlParameter("@proveedorid", int.Parse(fila.Cells["proveedoridid"].Value.ToString())),
            new SqlParameter("@nombre", fila.Cells["Nombre"].Value.ToString()),
            new SqlParameter("@telefono", decimal.Parse(fila.Cells["telefono"].Value.ToString())),
            new SqlParameter("@correo", decimal.Parse(fila.Cells["correo"].Value.ToString())),
            new SqlParameter("@credito", decimal.Parse(fila.Cells["credito"].Value.ToString())),
            new SqlParameter("@saldo", decimal.Parse(fila.Cells["saldo"].Value.ToString()))
        };

                // Ejecutar SP para actualizar
                cn.EjecutarSPNonQuery("spUpdateProveedor", parametros);

                MessageBox.Show("Producto actualizado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
