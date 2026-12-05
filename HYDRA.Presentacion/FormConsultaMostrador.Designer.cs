namespace HYDRA.Presentacion
{
    partial class FormConsultaMostrador
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblVendedorActivo;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Panel pnlBuscador;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnLimpiarFiltro;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Panel pnlSuperiorProductos;
        private System.Windows.Forms.Label lblTituloProductos;
        private System.Windows.Forms.DataGridView dgvProductosMostrador;
        private System.Windows.Forms.Panel pnlInferiorCajas;
        private System.Windows.Forms.Label lblTituloCajas;
        private System.Windows.Forms.DataGridView dgvUbicacionCajas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblVendedorActivo = new System.Windows.Forms.Label();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.pnlBuscador = new System.Windows.Forms.Panel();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnLimpiarFiltro = new System.Windows.Forms.Button();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlSuperiorProductos = new System.Windows.Forms.Panel();
            this.lblTituloProductos = new System.Windows.Forms.Label();
            this.dgvProductosMostrador = new System.Windows.Forms.DataGridView();
            this.pnlInferiorCajas = new System.Windows.Forms.Panel();
            this.lblTituloCajas = new System.Windows.Forms.Label();
            this.dgvUbicacionCajas = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlBuscador.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.pnlSuperiorProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductosMostrador)).BeginInit();
            this.pnlInferiorCajas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUbicacionCajas)).BeginInit();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(13, 17, 23);
            this.pnlHeader.Controls.Add(this.btnCerrarSesion);
            this.pnlHeader.Controls.Add(this.lblVendedorActivo);
            this.pnlHeader.Controls.Add(this.lblMarca);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1160, 68);

            // lblMarca
            this.lblMarca.AutoSize = true;
            this.lblMarca.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblMarca.ForeColor = System.Drawing.Color.FromArgb(0, 229, 255);
            this.lblMarca.Location = new System.Drawing.Point(20, 15);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Text = "HYDRA | CONSULTA MOSTRADOR";

            // lblVendedorActivo
            this.lblVendedorActivo.AutoSize = true;
            this.lblVendedorActivo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblVendedorActivo.ForeColor = System.Drawing.Color.LightGray;
            this.lblVendedorActivo.Location = new System.Drawing.Point(475, 23);
            this.lblVendedorActivo.Name = "lblVendedorActivo";
            this.lblVendedorActivo.Text = "Vendedor: -- | Modo: Solo Lectura";

            // btnCerrarSesion
            this.btnCerrarSesion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrarSesion.BackColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.btnCerrarSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarSesion.FlatAppearance.BorderSize = 0;
            this.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarSesion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.White;
            this.btnCerrarSesion.Location = new System.Drawing.Point(1008, 13);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(132, 42);
            this.btnCerrarSesion.Text = "Cerrar Sesión";
            this.btnCerrarSesion.UseVisualStyleBackColor = false;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);

            // pnlBuscador
            this.pnlBuscador.BackColor = System.Drawing.Color.FromArgb(24, 32, 44);
            this.pnlBuscador.Controls.Add(this.btnLimpiarFiltro);
            this.pnlBuscador.Controls.Add(this.txtBuscar);
            this.pnlBuscador.Controls.Add(this.lblBuscar);
            this.pnlBuscador.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBuscador.Location = new System.Drawing.Point(0, 68);
            this.pnlBuscador.Name = "pnlBuscador";
            this.pnlBuscador.Size = new System.Drawing.Size(1160, 76);

            // lblBuscar
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.White;
            this.lblBuscar.Location = new System.Drawing.Point(20, 24);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Text = "Buscar Producto / Código Caja:";

            // txtBuscar
            this.txtBuscar.BackColor = System.Drawing.Color.FromArgb(13, 17, 23);
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.txtBuscar.ForeColor = System.Drawing.Color.FromArgb(0, 229, 255);
            this.txtBuscar.Location = new System.Drawing.Point(315, 19);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(640, 34);
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);

            // btnLimpiarFiltro
            this.btnLimpiarFiltro.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.btnLimpiarFiltro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiarFiltro.FlatAppearance.BorderSize = 0;
            this.btnLimpiarFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiarFiltro.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnLimpiarFiltro.ForeColor = System.Drawing.Color.White;
            this.btnLimpiarFiltro.Location = new System.Drawing.Point(972, 17);
            this.btnLimpiarFiltro.Name = "btnLimpiarFiltro";
            this.btnLimpiarFiltro.Size = new System.Drawing.Size(168, 38);
            this.btnLimpiarFiltro.Text = "Mostrar Todo";
            this.btnLimpiarFiltro.UseVisualStyleBackColor = false;
            this.btnLimpiarFiltro.Click += new System.EventHandler(this.btnLimpiarFiltro_Click);

            // pnlContenido
            this.pnlContenido.Controls.Add(this.pnlInferiorCajas);
            this.pnlContenido.Controls.Add(this.pnlSuperiorProductos);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(0, 144);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(20);
            this.pnlContenido.Size = new System.Drawing.Size(1160, 560);

            // pnlSuperiorProductos
            this.pnlSuperiorProductos.Controls.Add(this.dgvProductosMostrador);
            this.pnlSuperiorProductos.Controls.Add(this.lblTituloProductos);
            this.pnlSuperiorProductos.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSuperiorProductos.Location = new System.Drawing.Point(20, 20);
            this.pnlSuperiorProductos.Name = "pnlSuperiorProductos";
            this.pnlSuperiorProductos.Size = new System.Drawing.Size(1120, 240);

            // lblTituloProductos
            this.lblTituloProductos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloProductos.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTituloProductos.ForeColor = System.Drawing.Color.FromArgb(0, 229, 255);
            this.lblTituloProductos.Location = new System.Drawing.Point(0, 0);
            this.lblTituloProductos.Name = "lblTituloProductos";
            this.lblTituloProductos.Size = new System.Drawing.Size(1120, 32);
            this.lblTituloProductos.Text = "1. EXISTENCIAS POR PRODUCTO (CLIC EN UN PRODUCTO PARA VER SUS CAJAS)";

            // dgvProductosMostrador
            this.dgvProductosMostrador.AllowUserToAddRows = false;
            this.dgvProductosMostrador.AllowUserToDeleteRows = false;
            this.dgvProductosMostrador.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductosMostrador.BackgroundColor = System.Drawing.Color.FromArgb(24, 32, 44);
            this.dgvProductosMostrador.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProductosMostrador.ColumnHeadersHeight = 36;
            this.dgvProductosMostrador.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProductosMostrador.EnableHeadersVisualStyles = false;
            this.dgvProductosMostrador.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dgvProductosMostrador.Location = new System.Drawing.Point(0, 32);
            this.dgvProductosMostrador.Name = "dgvProductosMostrador";
            this.dgvProductosMostrador.ReadOnly = true;
            this.dgvProductosMostrador.RowHeadersVisible = false;
            this.dgvProductosMostrador.RowTemplate.Height = 32;
            this.dgvProductosMostrador.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductosMostrador.Size = new System.Drawing.Size(1120, 208);
            this.dgvProductosMostrador.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductosMostrador_CellClick);
            this.dgvProductosMostrador.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvProductosMostrador_CellFormatting);

            // pnlInferiorCajas
            this.pnlInferiorCajas.Controls.Add(this.dgvUbicacionCajas);
            this.pnlInferiorCajas.Controls.Add(this.lblTituloCajas);
            this.pnlInferiorCajas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInferiorCajas.Location = new System.Drawing.Point(20, 260);
            this.pnlInferiorCajas.Name = "pnlInferiorCajas";
            this.pnlInferiorCajas.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.pnlInferiorCajas.Size = new System.Drawing.Size(1120, 280);

            // lblTituloCajas
            this.lblTituloCajas.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloCajas.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTituloCajas.ForeColor = System.Drawing.Color.White;
            this.lblTituloCajas.Location = new System.Drawing.Point(0, 14);
            this.lblTituloCajas.Name = "lblTituloCajas";
            this.lblTituloCajas.Size = new System.Drawing.Size(1120, 32);
            this.lblTituloCajas.Text = "2. UBICACIÓN FÍSICA DE CAJAS (MOSTRADOR / BODEGA / BLOQUEADAS)";

            // dgvUbicacionCajas
            this.dgvUbicacionCajas.AllowUserToAddRows = false;
            this.dgvUbicacionCajas.AllowUserToDeleteRows = false;
            this.dgvUbicacionCajas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUbicacionCajas.BackgroundColor = System.Drawing.Color.FromArgb(24, 32, 44);
            this.dgvUbicacionCajas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUbicacionCajas.ColumnHeadersHeight = 36;
            this.dgvUbicacionCajas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUbicacionCajas.EnableHeadersVisualStyles = false;
            this.dgvUbicacionCajas.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dgvUbicacionCajas.Location = new System.Drawing.Point(0, 46);
            this.dgvUbicacionCajas.Name = "dgvUbicacionCajas";
            this.dgvUbicacionCajas.ReadOnly = true;
            this.dgvUbicacionCajas.RowHeadersVisible = false;
            this.dgvUbicacionCajas.RowTemplate.Height = 32;
            this.dgvUbicacionCajas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUbicacionCajas.Size = new System.Drawing.Size(1120, 234);
            this.dgvUbicacionCajas.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvUbicacionCajas_CellFormatting);

            // FormConsultaMostrador
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 24, 32);
            this.ClientSize = new System.Drawing.Size(1160, 704);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlBuscador);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(1024, 650);
            this.Name = "FormConsultaMostrador";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HYDRA - Consulta Rápida de Mostrador";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBuscador.ResumeLayout(false);
            this.pnlBuscador.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.pnlSuperiorProductos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductosMostrador)).EndInit();
            this.pnlInferiorCajas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUbicacionCajas)).EndInit();
            this.ResumeLayout(false);
        }
    }
}