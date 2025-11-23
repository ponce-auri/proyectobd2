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

namespace proyectobd2.Mantenimiento
{
    public partial class Ordenes_pendientes : Form
    {
        public Ordenes_pendientes()
        {
            InitializeComponent();
        }

        private void Ordenes_pendientes_Load(object sender, EventArgs e)
        {
            Conector cn = new Conector();
            DataTable tabla = cn.Consultar("SELECT * FROM OrdenCompra");
            dataGridView1.DataSource = tabla;
        }
    }
}
