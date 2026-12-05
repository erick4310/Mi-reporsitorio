namespace HYDRA.Presentacion
{
    partial class UcSalidaBodega
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.Label lblTituloModulo;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigoBarrasSalida;
        private System.Windows.Forms.Label lblDestino;
        private System.Windows.Forms.ComboBox cmbNuevoEstatus;
        private System.Windows.Forms.Button btnRegistrarSalida;
        private System.Windows.Forms.Label lblConfirmacionSalida;
        private System.Windows.Forms.Panel pnlAlertaStock;
        private System.Windows.Forms.Label lblAlertaStock;
        private System.Windows.Forms.Panel pnlListado;
        private System.Windows.Forms.Label lblTablaTitulo;
        private System.Windows.Forms.DataGridView dgvCajasSalida;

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
            this.txtCodigoBarrasSalida = new System.Windows.Forms.TextBox();
            this.lblDestino = new System.Windows.Forms.Label();
            this.cmbNuevoEstatus = new System.Windows.Forms.ComboBox();
            this.btnRegistrarSalida = new System.Windows.Forms.Button();
            this.lblConfirmacionSalida = new System.Windows.Forms.Label();
            this.pnlAlertaStock = new System.Windows.Forms.Panel();
            this.lblAlertaStock = new System.Windows.Forms.Label();
            this.pnlListado = new System.Windows.Forms.Panel();
            this.lblTablaTitulo = new System.Windows.Forms.Label();
            this.dgvCajasSalida = new System.Windows.Forms.DataGridView();
            this.pnlFormulario.SuspendLayout();
            this.pnlAlertaStock.SuspendLayout();
            this.pnlListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCajasSalida)).BeginInit();
            this.SuspendLayout();

            // pnlFormulario
            this.pnlFormulario.BackColor = System.Drawing.Color.FromArgb(24, 32, 44);
            this.pnlFormulario.Controls.Add(this.pnlAlertaStock);
            this.pnlFormulario.Controls.Add(this.lblConfirmacionSalida);
            this.pnlFormulario.Controls.Add(this.btnRegistrarSalida);
            this.pnlFormulario.Controls.Add(this.cmbNuevoEstatus);
            this.pnlFormulario.Controls.Add(this.lblDestino);
            this.pnlFormulario.Controls.Add(this.txtCodigoBarrasSalida);
            this.pnlFormulario.Controls.Add(this.lblCodigo);
            this.pnlFormulario.Controls.Add(this.lblTituloModulo);
            this.pnlFormulario.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFormulario.Location = new System.Drawing.Point(0, 0);
            this.pnlFormulario.Name = "pnlFormulario";
            this.pnlFormulario.Size = new System.Drawing.Size(475, 526);

            // lblTituloModulo
            this.lblTituloModulo.AutoSize = true;
            this.lblTituloModulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTituloModulo.ForeColor = System.Drawing.Color.FromArgb(41, 182, 246);
            this.lblTituloModulo.Location = new System.Drawing.Point(15, 14);
            this.lblTituloModulo.Name = "lblTituloModulo";
            this.lblTituloModulo.Text = "SALIDA DE CAJA DE BODEGA";

            // lblCodigo
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCodigo.ForeColor = System.Drawing.Color.White;
            this.lblCodigo.Location = new System.Drawing.Point(15, 56);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Text = "Código de Caja (Escanea o selecciona en tabla):";

            // txtCodigoBarrasSalida
            this.txtCodigoBarrasSalida.BackColor = System.Drawing.Color.FromArgb(13, 17, 23);
            this.txtCodigoBarrasSalida.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCodigoBarrasSalida.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.txtCodigoBarrasSalida.ForeColor = System.Drawing.Color.FromArgb(41, 182, 246);
            this.txtCodigoBarrasSalida.Location = new System.Drawing.Point(15, 84);
            this.txtCodigoBarrasSalida.Name = "txtCodigoBarrasSalida";
            this.txtCodigoBarrasSalida.Size = new System.Drawing.Size(440, 34);
            this.txtCodigoBarrasSalida.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCodigoBarrasSalida_KeyPress);

            // lblDestino
            this.lblDestino.AutoSize = true;
            this.lblDestino.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDestino.ForeColor = System.Drawing.Color.White;
            this.lblDestino.Location = new System.Drawing.Point(15, 132);
            this.lblDestino.Name = "lblDestino";
            this.lblDestino.Text = "Destino / Estatus de Salida:";

            // cmbNuevoEstatus
            this.cmbNuevoEstatus.BackColor = System.Drawing.Color.FromArgb(30, 39, 50);
            this.cmbNuevoEstatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNuevoEstatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbNuevoEstatus.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.cmbNuevoEstatus.ForeColor = System.Drawing.Color.White;
            this.cmbNuevoEstatus.Items.AddRange(new object[] { "Vendido", "Mostrador" });
            this.cmbNuevoEstatus.Location = new System.Drawing.Point(15, 160);
            this.cmbNuevoEstatus.Name = "cmbNuevoEstatus";
            this.cmbNuevoEstatus.Size = new System.Drawing.Size(440, 33);

            // btnRegistrarSalida
            this.btnRegistrarSalida.BackColor = System.Drawing.Color.FromArgb(2, 136, 209);
            this.btnRegistrarSalida.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrarSalida.FlatAppearance.BorderSize = 0;
            this.btnRegistrarSalida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarSalida.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarSalida.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarSalida.Location = new System.Drawing.Point(15, 212);
            this.btnRegistrarSalida.Name = "btnRegistrarSalida";
            this.btnRegistrarSalida.Size = new System.Drawing.Size(440, 58);
            this.btnRegistrarSalida.Text = "Registrar Salida";
            this.btnRegistrarSalida.UseVisualStyleBackColor = false;
            this.btnRegistrarSalida.Click += new System.EventHandler(this.btnRegistrarSalida_Click);

            // lblConfirmacionSalida
            this.lblConfirmacionSalida.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblConfirmacionSalida.ForeColor = System.Drawing.Color.FromArgb(105, 240, 174);
            this.lblConfirmacionSalida.Location = new System.Drawing.Point(15, 282);
            this.lblConfirmacionSalida.Name = "lblConfirmacionSalida";
            this.lblConfirmacionSalida.Size = new System.Drawing.Size(440, 68);
            this.lblConfirmacionSalida.Text = "";

            // pnlAlertaStock (Banner alertaStockMinimo("Reabastecer"))
            this.pnlAlertaStock.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
            this.pnlAlertaStock.Controls.Add(this.lblAlertaStock);
            this.pnlAlertaStock.Location = new System.Drawing.Point(15, 360);
            this.pnlAlertaStock.Name = "pnlAlertaStock";
            this.pnlAlertaStock.Padding = new System.Windows.Forms.Padding(12);
            this.pnlAlertaStock.Size = new System.Drawing.Size(440, 145);
            this.pnlAlertaStock.Visible = false;

            // lblAlertaStock
            this.lblAlertaStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAlertaStock.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAlertaStock.ForeColor = System.Drawing.Color.White;
            this.lblAlertaStock.Location = new System.Drawing.Point(12, 12);
            this.lblAlertaStock.Name = "lblAlertaStock";
            this.lblAlertaStock.Size = new System.Drawing.Size(416, 121);
            this.lblAlertaStock.Text = "⚠ ALERTA DE STOCK MÍNIMO: REABASTECER";
            this.lblAlertaStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // pnlListado
            this.pnlListado.Controls.Add(this.dgvCajasSalida);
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
            this.lblTablaTitulo.Text = "CAJAS DISPONIBLES / BLOQUEADAS (CLIC PARA SELECCIONAR)";

            // dgvCajasSalida
            this.dgvCajasSalida.AllowUserToAddRows = false;
            this.dgvCajasSalida.AllowUserToDeleteRows = false;
            this.dgvCajasSalida.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCajasSalida.BackgroundColor = System.Drawing.Color.FromArgb(24, 32, 44);
            this.dgvCajasSalida.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCajasSalida.ColumnHeadersHeight = 38;
            this.dgvCajasSalida.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCajasSalida.EnableHeadersVisualStyles = false;
            this.dgvCajasSalida.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dgvCajasSalida.Location = new System.Drawing.Point(18, 46);
            this.dgvCajasSalida.Name = "dgvCajasSalida";
            this.dgvCajasSalida.ReadOnly = true;
            this.dgvCajasSalida.RowHeadersVisible = false;
            this.dgvCajasSalida.RowTemplate.Height = 32;
            this.dgvCajasSalida.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCajasSalida.Size = new System.Drawing.Size(646, 475);
            this.dgvCajasSalida.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCajasSalida_CellClick);

            // UcSalidaBodega
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 24, 32);
            this.Controls.Add(this.pnlListado);
            this.Controls.Add(this.pnlFormulario);
            this.Name = "UcSalidaBodega";
            this.Size = new System.Drawing.Size(1144, 526);
            this.pnlFormulario.ResumeLayout(false);
            this.pnlFormulario.PerformLayout();
            this.pnlAlertaStock.ResumeLayout(false);
            this.pnlListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCajasSalida)).EndInit();
            this.ResumeLayout(false);
        }
    }
}