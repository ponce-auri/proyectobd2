using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace proyectobd2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void consultaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mantenimiento.Saldo_proveedores forma = new Mantenimiento.Saldo_proveedores();
            forma.MdiParent = this;
            forma.Show();
        }

        private void consultaInventarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mantenimiento.consul_inv forma = new Mantenimiento.consul_inv();
            forma.MdiParent = this;
            forma.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Mantenimiento.Saldo_Cuentas forma = new Mantenimiento.Saldo_Cuentas();
            forma.MdiParent = this;
            forma.Show();
        }

        private void existenciaBodegasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mantenimiento.Existencia_bod forma = new Mantenimiento.Existencia_bod();
            forma.MdiParent = this;
            forma.Show();
        }

        private void agregarProductoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mantenimiento.Agg_product forma = new Mantenimiento.Agg_product();
            forma.MdiParent = this;
            forma.Show();
        }

        private void facturaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void agregarClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mantenimiento.Agg_Clientes forma = new Mantenimiento.Agg_Clientes();
            forma.MdiParent = this;
            forma.Show();
        }

        private void ordenesPendientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mantenimiento.Ordenes_pendientes forma = new Mantenimiento.Ordenes_pendientes();
            forma.MdiParent = this;
            forma.Show();
        }

        private void movimientoInventarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mantenimiento.Mov_inventario forma = new Mantenimiento.Mov_inventario();
            forma.MdiParent = this;
            forma.Show();
        }

        private void agregarProveedorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mantenimiento.Agg_proveedor forma = new Mantenimiento.Agg_proveedor();
            forma.MdiParent = this;
            forma.Show();
        }
    }
}
