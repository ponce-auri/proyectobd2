namespace proyectobd2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            consultasToolStripMenuItem = new ToolStripMenuItem();
            consultaInventarioToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            consultaToolStripMenuItem = new ToolStripMenuItem();
            existenciaBodegasToolStripMenuItem = new ToolStripMenuItem();
            ordenesPendientesToolStripMenuItem = new ToolStripMenuItem();
            movimientoInventarioToolStripMenuItem = new ToolStripMenuItem();
            agregarToolStripMenuItem = new ToolStripMenuItem();
            agregarClienteToolStripMenuItem = new ToolStripMenuItem();
            agregarProveedorToolStripMenuItem = new ToolStripMenuItem();
            agregarProductoToolStripMenuItem = new ToolStripMenuItem();
            facturacionToolStripMenuItem = new ToolStripMenuItem();
            facturaToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { consultasToolStripMenuItem, agregarToolStripMenuItem, facturacionToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // consultasToolStripMenuItem
            // 
            consultasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { consultaInventarioToolStripMenuItem, toolStripMenuItem1, consultaToolStripMenuItem, existenciaBodegasToolStripMenuItem, ordenesPendientesToolStripMenuItem, movimientoInventarioToolStripMenuItem });
            consultasToolStripMenuItem.Name = "consultasToolStripMenuItem";
            consultasToolStripMenuItem.Size = new Size(71, 20);
            consultasToolStripMenuItem.Text = "Consultas";
            // 
            // consultaInventarioToolStripMenuItem
            // 
            consultaInventarioToolStripMenuItem.Name = "consultaInventarioToolStripMenuItem";
            consultaInventarioToolStripMenuItem.Size = new Size(223, 22);
            consultaInventarioToolStripMenuItem.Text = "Consulta inventario";
            consultaInventarioToolStripMenuItem.Click += consultaInventarioToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(223, 22);
            toolStripMenuItem1.Text = "Consulta Cuentas Bancarias ";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // consultaToolStripMenuItem
            // 
            consultaToolStripMenuItem.Name = "consultaToolStripMenuItem";
            consultaToolStripMenuItem.Size = new Size(223, 22);
            consultaToolStripMenuItem.Text = "Consulta saldo proveedores";
            consultaToolStripMenuItem.Click += consultaToolStripMenuItem_Click;
            // 
            // existenciaBodegasToolStripMenuItem
            // 
            existenciaBodegasToolStripMenuItem.Name = "existenciaBodegasToolStripMenuItem";
            existenciaBodegasToolStripMenuItem.Size = new Size(223, 22);
            existenciaBodegasToolStripMenuItem.Text = "Existencia Bodegas";
            existenciaBodegasToolStripMenuItem.Click += existenciaBodegasToolStripMenuItem_Click;
            // 
            // ordenesPendientesToolStripMenuItem
            // 
            ordenesPendientesToolStripMenuItem.Name = "ordenesPendientesToolStripMenuItem";
            ordenesPendientesToolStripMenuItem.Size = new Size(223, 22);
            ordenesPendientesToolStripMenuItem.Text = "Ordenes pendientes";
            ordenesPendientesToolStripMenuItem.Click += ordenesPendientesToolStripMenuItem_Click;
            // 
            // movimientoInventarioToolStripMenuItem
            // 
            movimientoInventarioToolStripMenuItem.Name = "movimientoInventarioToolStripMenuItem";
            movimientoInventarioToolStripMenuItem.Size = new Size(223, 22);
            movimientoInventarioToolStripMenuItem.Text = "Movimiento Inventario";
            movimientoInventarioToolStripMenuItem.Click += movimientoInventarioToolStripMenuItem_Click;
            // 
            // agregarToolStripMenuItem
            // 
            agregarToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { agregarClienteToolStripMenuItem, agregarProveedorToolStripMenuItem, agregarProductoToolStripMenuItem });
            agregarToolStripMenuItem.Name = "agregarToolStripMenuItem";
            agregarToolStripMenuItem.Size = new Size(61, 20);
            agregarToolStripMenuItem.Text = "Agregar";
            // 
            // agregarClienteToolStripMenuItem
            // 
            agregarClienteToolStripMenuItem.Name = "agregarClienteToolStripMenuItem";
            agregarClienteToolStripMenuItem.Size = new Size(180, 22);
            agregarClienteToolStripMenuItem.Text = "Agregar Cliente";
            agregarClienteToolStripMenuItem.Click += agregarClienteToolStripMenuItem_Click;
            // 
            // agregarProveedorToolStripMenuItem
            // 
            agregarProveedorToolStripMenuItem.Name = "agregarProveedorToolStripMenuItem";
            agregarProveedorToolStripMenuItem.Size = new Size(180, 22);
            agregarProveedorToolStripMenuItem.Text = "Agregar Proveedor";
            agregarProveedorToolStripMenuItem.Click += agregarProveedorToolStripMenuItem_Click;
            // 
            // agregarProductoToolStripMenuItem
            // 
            agregarProductoToolStripMenuItem.Name = "agregarProductoToolStripMenuItem";
            agregarProductoToolStripMenuItem.Size = new Size(180, 22);
            agregarProductoToolStripMenuItem.Text = "Agregar producto";
            agregarProductoToolStripMenuItem.Click += agregarProductoToolStripMenuItem_Click;
            // 
            // facturacionToolStripMenuItem
            // 
            facturacionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { facturaToolStripMenuItem });
            facturacionToolStripMenuItem.Name = "facturacionToolStripMenuItem";
            facturacionToolStripMenuItem.Size = new Size(84, 20);
            facturacionToolStripMenuItem.Text = "Facturacion ";
            // 
            // facturaToolStripMenuItem
            // 
            facturaToolStripMenuItem.Name = "facturaToolStripMenuItem";
            facturaToolStripMenuItem.Size = new Size(113, 22);
            facturaToolStripMenuItem.Text = "Factura";
            facturaToolStripMenuItem.Click += facturaToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem consultasToolStripMenuItem;
        private ToolStripMenuItem consultaInventarioToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem consultaToolStripMenuItem;
        private ToolStripMenuItem agregarToolStripMenuItem;
        private ToolStripMenuItem agregarClienteToolStripMenuItem;
        private ToolStripMenuItem agregarProveedorToolStripMenuItem;
        private ToolStripMenuItem facturacionToolStripMenuItem;
        private ToolStripMenuItem facturaToolStripMenuItem;
        private ToolStripMenuItem existenciaBodegasToolStripMenuItem;
        private ToolStripMenuItem agregarProductoToolStripMenuItem;
        private ToolStripMenuItem ordenesPendientesToolStripMenuItem;
        private ToolStripMenuItem movimientoInventarioToolStripMenuItem;
    }
}
