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
    public partial class Existencia_bod : Form
    {
        public Existencia_bod()
        {
            InitializeComponent();
        }

        private void Existencia_bod_Load(object sender, EventArgs e)
        {
            Conector cn = new Conector();
            DataTable tabla = cn.Consultar("SELECT * FROM vExistenciasPorBodega");
            dataGridView1.DataSource = tabla;
        }
    }
}
