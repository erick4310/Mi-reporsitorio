namespace HYDRA.Presentacion
{
    partial class UcEntradaBodega
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.Label lblTituloModulo;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigoBarras;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.ComboBox cmbProducto;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.ComboBox cmbProveedor;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown nudCantidadPiezas;
        private System.Windows.Forms.Label lblPasillo;
        private System.Windows.Forms.ComboBox cmbPasillo;
        private System.Windows.Forms.Label lblPedimento;
        private System.Windows.Forms.TextBox txtPedimento;
        private System.Windows.Forms.Button btnRegistrarEntrada;
        private System.Windows.Forms.Label lblConfirmacion;
        private System.Windows.Forms.Panel pnlListado;
        private System.Windows.Forms.Label lblTablaTitulo;
        private System.Windows.Forms.DataGridView dgvCajasBodega;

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
            this.pnlFormulario = new System.Windows.Forms.Panel();
            this.lblTituloModulo = new System.Windows.Forms.Label();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigoBarras = new System.Windows.Forms.TextBox();
            this.lblProducto = new System.Windows.Forms.Label();
            this.cmbProducto = new System.Windows.Forms.ComboBox();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.cmbProveedor = new System.Windows.Forms.ComboBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.nudCantidadPiezas = new System.Windows.Forms.NumericUpDown();
            this.lblPasillo = new System.Windows.Forms.Label();
            this.cmbPasillo = new System.Windows.Forms.ComboBox();
            this.lblPedimento = new System.Windows.Forms.Label();
            this.txtPedimento = new System.Windows.Forms.TextBox();
            this.btnRegistrarEntrada = new System.Windows.Forms.Button();
            this.lblConfirmacion = new System.Windows.Forms.Label();
            this.pnlListado = new System.Windows.Forms.Panel();
            this.lblTablaTitulo = new System.Windows.Forms.Label();
            this.dgvCajasBodega = new System.Windows.Forms.DataGridView();
            this.pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadPiezas)).BeginInit();
            this.pnlListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCajasBodega)).BeginInit();
            this.SuspendLayout();

            // pnlFormulario
            this.pnlFormulario.BackColor = System.Drawing.Color.FromArgb(24, 32, 44);
            this.pnlFormulario.Controls.Add(this.lblConfirmacion);
            this.pnlFormulario.Controls.Add(this.btnRegistrarEntrada);
            this.pnlFormulario.Controls.Add(this.txtPedimento);
            this.pnlFormulario.Controls.Add(this.lblPedimento);
            this.pnlFormulario.Controls.Add(this.cmbPasillo);
            this.pnlFormulario.Controls.Add(this.lblPasillo);
            this.pnlFormulario.Controls.Add(this.nudCantidadPiezas);
            this.pnlFormulario.Controls.Add(this.lblCantidad);
            this.pnlFormulario.Controls.Add(this.cmbProveedor);
            this.pnlFormulario.Controls.Add(this.lblProveedor);
            this.pnlFormulario.Controls.Add(this.cmbProducto);
            this.pnlFormulario.Controls.Add(this.lblProducto);
            this.pnlFormulario.Controls.Add(this.txtCodigoBarras);
            this.pnlFormulario.Controls.Add(this.lblCodigo);
            this.pnlFormulario.Controls.Add(this.lblTituloModulo);
            this.pnlFormulario.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFormulario.Location = new System.Drawing.Point(0, 0);
            this.pnlFormulario.Name = "pnlFormulario";
            this.pnlFormulario.Size = new System.Drawing.Size(475, 526);

            // lblTituloModulo
            this.lblTituloModulo.AutoSize = true;
            this.lblTituloModulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTituloModulo.ForeColor = System.Drawing.Color.FromArgb(0, 229, 255);
            this.lblTituloModulo.Location = new System.Drawing.Point(15, 12);
            this.lblTituloModulo.Name = "lblTituloModulo";
            this.lblTituloModulo.Size = new System.Drawing.Size(340, 28);
            this.lblTituloModulo.Text = "ENTRADA DE CAJA A BODEGA";

            // lblCodigo
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCodigo.ForeColor = System.Drawing.Color.White;
            this.lblCodigo.Location = new System.Drawing.Point(15, 48);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Text = "Código de Barras / Folio Caja (id_caja):";

            // txtCodigoBarras
            this.txtCodigoBarras.BackColor = System.Drawing.Color.FromArgb(13, 17, 23);
            this.txtCodigoBarras.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCodigoBarras.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.txtCodigoBarras.ForeColor = System.Drawing.Color.FromArgb(0, 229, 255);
            this.txtCodigoBarras.Location = new System.Drawing.Point(15, 74);
            this.txtCodigoBarras.Name = "txtCodigoBarras";
            this.txtCodigoBarras.Size = new System.Drawing.Size(440, 32);
            this.txtCodigoBarras.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCodigoBarras_KeyPress);

            // lblProducto
            this.lblProducto.AutoSize = true;
            this.lblProducto.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblProducto.ForeColor = System.Drawing.Color.White;
            this.lblProducto.Location = new System.Drawing.Point(15, 114);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.Text = "Producto (Catálogo):";

            // cmbProducto
            this.cmbProducto.BackColor = System.Drawing.Color.FromArgb(30, 39, 50);
            this.cmbProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbProducto.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.cmbProducto.ForeColor = System.Drawing.Color.White;
            this.cmbProducto.Location = new System.Drawing.Point(15, 140);
            this.cmbProducto.Name = "cmbProducto";
            this.cmbProducto.Size = new System.Drawing.Size(440, 31);

            // lblProveedor
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblProveedor.ForeColor = System.Drawing.Color.White;
            this.lblProveedor.Location = new System.Drawing.Point(15, 180);
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.Text = "Proveedor de Importación:";

            // cmbProveedor
            this.cmbProveedor.BackColor = System.Drawing.Color.FromArgb(30, 39, 50);
            this.cmbProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProveedor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbProveedor.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.cmbProveedor.ForeColor = System.Drawing.Color.White;
            this.cmbProveedor.Location = new System.Drawing.Point(15, 206);
            this.cmbProveedor.Name = "cmbProveedor";
            this.cmbProveedor.Size = new System.Drawing.Size(440, 31);

            // lblCantidad
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCantidad.ForeColor = System.Drawing.Color.White;
            this.lblCantidad.Location = new System.Drawing.Point(15, 246);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Text = "Piezas / Caja:";

            // nudCantidadPiezas
            this.nudCantidadPiezas.BackColor = System.Drawing.Color.FromArgb(30, 39, 50);
            this.nudCantidadPiezas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudCantidadPiezas.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.nudCantidadPiezas.ForeColor = System.Drawing.Color.White;
            this.nudCantidadPiezas.Location = new System.Drawing.Point(15, 272);
            this.nudCantidadPiezas.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudCantidadPiezas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCantidadPiezas.Name = "nudCantidadPiezas";
            this.nudCantidadPiezas.Size = new System.Drawing.Size(140, 32);
            this.nudCantidadPiezas.Value = new decimal(new int[] { 12, 0, 0, 0 });

            // lblPasillo
            this.lblPasillo.AutoSize = true;
            this.lblPasillo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPasillo.ForeColor = System.Drawing.Color.White;
            this.lblPasillo.Location = new System.Drawing.Point(175, 246);
            this.lblPasillo.Name = "lblPasillo";
            this.lblPasillo.Text = "Ubicación (Pasillo / Rack):";

            // cmbPasillo
            this.cmbPasillo.BackColor = System.Drawing.Color.FromArgb(30, 39, 50);
            this.cmbPasillo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPasillo.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.cmbPasillo.ForeColor = System.Drawing.Color.White;
            this.cmbPasillo.Items.AddRange(new object[] {
                "Pasillo A - Rack 1",
                "Pasillo A - Rack 2",
                "Pasillo B - Rack 1",
                "Pasillo B - Rack 2",
                "Pasillo C - Rack 1"
            });
            this.cmbPasillo.Location = new System.Drawing.Point(175, 272);
            this.cmbPasillo.Name = "cmbPasillo";
            this.cmbPasillo.Size = new System.Drawing.Size(280, 31);

            // lblPedimento
            this.lblPedimento.AutoSize = true;
            this.lblPedimento.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPedimento.ForeColor = System.Drawing.Color.White;
            this.lblPedimento.Location = new System.Drawing.Point(15, 312);
            this.lblPedimento.Name = "lblPedimento";
            this.lblPedimento.Text = "No. Factura / Pedimento Aduanal (máx. 15):";

            // txtPedimento
            this.txtPedimento.BackColor = System.Drawing.Color.FromArgb(30, 39, 50);
            this.txtPedimento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPedimento.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtPedimento.ForeColor = System.Drawing.Color.White;
            this.txtPedimento.Location = new System.Drawing.Point(15, 338);
            this.txtPedimento.MaxLength = 15;
            this.txtPedimento.Name = "txtPedimento";
            this.txtPedimento.Size = new System.Drawing.Size(440, 31);
            this.txtPedimento.Text = "26-47-3812-0030";

            // btnRegistrarEntrada
            this.btnRegistrarEntrada.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.btnRegistrarEntrada.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrarEntrada.FlatAppearance.BorderSize = 0;
            this.btnRegistrarEntrada.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarEntrada.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarEntrada.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarEntrada.Location = new System.Drawing.Point(15, 384);
            this.btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            this.btnRegistrarEntrada.Size = new System.Drawing.Size(440, 56);
            this.btnRegistrarEntrada.Text = "Registrar Entrada";
            this.btnRegistrarEntrada.UseVisualStyleBackColor = false;
            this.btnRegistrarEntrada.Click += new System.EventHandler(this.btnRegistrarEntrada_Click);

            // lblConfirmacion
            this.lblConfirmacion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblConfirmacion.ForeColor = System.Drawing.Color.FromArgb(105, 240, 174);
            this.lblConfirmacion.Location = new System.Drawing.Point(15, 448);
            this.lblConfirmacion.Name = "lblConfirmacion";
            this.lblConfirmacion.Size = new System.Drawing.Size(440, 62);
            this.lblConfirmacion.Text = "";

            // pnlListado
            this.pnlListado.Controls.Add(this.dgvCajasBodega);
            this.pnlListado.Controls.Add(this.lblTablaTitulo);
            this.pnlListado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlListado.Location = new System.Drawing.Point(475, 0);
            this.pnlListado.Name = "pnlListado";
            this.pnlListado.Padding = new System.Windows.Forms.Padding(18, 12, 5, 5);
            this.pnlListado.Size = new System.Drawing.Size(669, 526);

            // lblTablaTitulo
            this.lblTablaTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTablaTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTablaTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTablaTitulo.Location = new System.Drawing.Point(18, 12);
            this.lblTablaTitulo.Name = "lblTablaTitulo";
            this.lblTablaTitulo.Size = new System.Drawing.Size(646, 34);
            this.lblTablaTitulo.Text = "INVENTARIO ACTIVO EN BODEGA (ESTATUS: BODEGA)";

            // dgvCajasBodega
            this.dgvCajasBodega.AllowUserToAddRows = false;
            this.dgvCajasBodega.AllowUserToDeleteRows = false;
            this.dgvCajasBodega.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCajasBodega.BackgroundColor = System.Drawing.Color.FromArgb(24, 32, 44);
            this.dgvCajasBodega.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCajasBodega.ColumnHeadersHeight = 38;
            this.dgvCajasBodega.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCajasBodega.EnableHeadersVisualStyles = false;
            this.dgvCajasBodega.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dgvCajasBodega.Location = new System.Drawing.Point(18, 46);
            this.dgvCajasBodega.Name = "dgvCajasBodega";
            this.dgvCajasBodega.ReadOnly = true;
            this.dgvCajasBodega.RowHeadersVisible = false;
            this.dgvCajasBodega.RowTemplate.Height = 32;
            this.dgvCajasBodega.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCajasBodega.Size = new System.Drawing.Size(646, 475);

            // UcEntradaBodega
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 24, 32);
            this.Controls.Add(this.pnlListado);
            this.Controls.Add(this.pnlFormulario);
            this.Name = "UcEntradaBodega";
            this.Size = new System.Drawing.Size(1144, 526);
            this.pnlFormulario.ResumeLayout(false);
            this.pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadPiezas)).EndInit();
            this.pnlListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCajasBodega)).EndInit();
            this.ResumeLayout(false);
        }
    }
}