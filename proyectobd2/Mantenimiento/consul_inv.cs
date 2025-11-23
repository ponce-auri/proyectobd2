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
using Microsoft.Data.SqlClient;
using proyectobd2.clases;

namespace proyectobd2.Mantenimiento
{
    public partial class consul_inv : Form
    {
        public consul_inv()
        {
            InitializeComponent();
        }

        private void consul_inv_Load(object sender, EventArgs e)
        {
            Conector cn = new Conector();
            DataTable tabla = cn.Consultar("SELECT * FROM Producto");
            dataGridView1.DataSource = tabla;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }
    }
}
