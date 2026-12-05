namespace HYDRA.Presentacion
{
    partial class UcReporteMerma
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.Label lblTituloModulo;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigoBarrasMerma;
        private System.Windows.Forms.Label lblMotivo;
        private System.Windows.Forms.ComboBox cmbMotivoDefecto;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
        private System.Windows.Forms.Button btnReportarMerma;
        private System.Windows.Forms.Label lblConfirmacionMerma;
        private System.Windows.Forms.Panel pnlListado;
        private System.Windows.Forms.Label lblTablaTitulo;
        private System.Windows.Forms.DataGridView dgvCajasMerma;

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
            this.txtCodigoBarrasMerma = new System.Windows.Forms.TextBox();
            this.lblMotivo = new System.Windows.Forms.Label();
            this.cmbMotivoDefecto = new System.Windows.Forms.ComboBox();
            this.lblObservacion = new System.Windows.Forms.Label();
            this.txtObservacion = new System.Windows.Forms.TextBox();
            this.btnReportarMerma = new System.Windows.Forms.Button();
            this.lblConfirmacionMerma = new System.Windows.Forms.Label();
            this.pnlListado = new System.Windows.Forms.Panel();
            this.lblTablaTitulo = new System.Windows.Forms.Label();
            this.dgvCajasMerma = new System.Windows.Forms.DataGridView();
            this.pnlFormulario.SuspendLayout();
            this.pnlListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCajasMerma)).BeginInit();
            this.SuspendLayout();

            // pnlFormulario
            this.pnlFormulario.BackColor = System.Drawing.Color.FromArgb(24, 32, 44);
            this.pnlFormulario.Controls.Add(this.lblConfirmacionMerma);
            this.pnlFormulario.Controls.Add(this.btnReportarMerma);
            this.pnlFormulario.Controls.Add(this.txtObservacion);
            this.pnlFormulario.Controls.Add(this.lblObservacion);
            this.pnlFormulario.Controls.Add(this.cmbMotivoDefecto);
            this.pnlFormulario.Controls.Add(this.lblMotivo);
            this.pnlFormulario.Controls.Add(this.txtCodigoBarrasMerma);
            this.pnlFormulario.Controls.Add(this.lblCodigo);
            this.pnlFormulario.Controls.Add(this.lblTituloModulo);
            this.pnlFormulario.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFormulario.Location = new System.Drawing.Point(0, 0);
            this.pnlFormulario.Name = "pnlFormulario";
            this.pnlFormulario.Size = new System.Drawing.Size(475, 526);

            // lblTituloModulo
            this.lblTituloModulo.AutoSize = true;
            this.lblTituloModulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTituloModulo.ForeColor = System.Drawing.Color.FromArgb(255, 82, 82);
            this.lblTituloModulo.Location = new System.Drawing.Point(15, 14);
            this.lblTituloModulo.Name = "lblTituloModulo";
            this.lblTituloModulo.Text = "REPORTE DE MERMA Y BLOQUEO";

            // lblCodigo
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCodigo.ForeColor = System.Drawing.Color.White;
            this.lblCodigo.Location = new System.Drawing.Point(15, 52);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Text = "Código de Caja (Escanea o selecciona en tabla):";

            // txtCodigoBarrasMerma
            this.txtCodigoBarrasMerma.BackColor = System.Drawing.Color.FromArgb(13, 17, 23);
            this.txtCodigoBarrasMerma.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCodigoBarrasMerma.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.txtCodigoBarrasMerma.ForeColor = System.Drawing.Color.FromArgb(255, 138, 128);
            this.txtCodigoBarrasMerma.Location = new System.Drawing.Point(15, 78);
            this.txtCodigoBarrasMerma.Name = "txtCodigoBarrasMerma";
            this.txtCodigoBarrasMerma.Size = new System.Drawing.Size(440, 32);

            // lblMotivo
            this.lblMotivo.AutoSize = true;
            this.lblMotivo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMotivo.ForeColor = System.Drawing.Color.White;
            this.lblMotivo.Location = new System.Drawing.Point(15, 120);
            this.lblMotivo.Name = "lblMotivo";
            this.lblMotivo.Text = "Motivo del Defecto / Bloqueo:";

            // cmbMotivoDefecto
            this.cmbMotivoDefecto.BackColor = System.Drawing.Color.FromArgb(30, 39, 50);
            this.cmbMotivoDefecto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMotivoDefecto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMotivoDefecto.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.cmbMotivoDefecto.ForeColor = System.Drawing.Color.White;
            this.cmbMotivoDefecto.Items.AddRange(new object[] {
                "Empaque Defectuoso",
                "Daño en Traslado / Maniobra",
                "Producto Dañado de Fábrica",
                "Humedad / Contaminación",
                "Artículo Descontinuado"
            });
            this.cmbMotivoDefecto.Location = new System.Drawing.Point(15, 146);
            this.cmbMotivoDefecto.Name = "cmbMotivoDefecto";
            this.cmbMotivoDefecto.Size = new System.Drawing.Size(440, 31);

            // lblObservacion
            this.lblObservacion.AutoSize = true;
            this.lblObservacion.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblObservacion.ForeColor = System.Drawing.Color.White;
            this.lblObservacion.Location = new System.Drawing.Point(15, 188);
            this.lblObservacion.Name = "lblObservacion";
            this.lblObservacion.Text = "Observación / Justificación Obligatoria (CA-05.2):";

            // txtObservacion
            this.txtObservacion.BackColor = System.Drawing.Color.FromArgb(30, 39, 50);
            this.txtObservacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtObservacion.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtObservacion.ForeColor = System.Drawing.Color.White;
            this.txtObservacion.Location = new System.Drawing.Point(15, 214);
            this.txtObservacion.MaxLength = 500;
            this.txtObservacion.Multiline = true;
            this.txtObservacion.Name = "txtObservacion";
            this.txtObservacion.Size = new System.Drawing.Size(440, 125);

            // btnReportarMerma
            this.btnReportarMerma.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
            this.btnReportarMerma.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReportarMerma.FlatAppearance.BorderSize = 0;
            this.btnReportarMerma.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportarMerma.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnReportarMerma.ForeColor = System.Drawing.Color.White;
            this.btnReportarMerma.Location = new System.Drawing.Point(15, 354);
            this.btnReportarMerma.Name = "btnReportarMerma";
            this.btnReportarMerma.Size = new System.Drawing.Size(440, 58);
            this.btnReportarMerma.Text = "Bloquear Caja por Merma";
            this.btnReportarMerma.UseVisualStyleBackColor = false;
            this.btnReportarMerma.Click += new System.EventHandler(this.btnReportarMerma_Click);

            // lblConfirmacionMerma
            this.lblConfirmacionMerma.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblConfirmacionMerma.ForeColor = System.Drawing.Color.FromArgb(255, 213, 79);
            this.lblConfirmacionMerma.Location = new System.Drawing.Point(15, 422);
            this.lblConfirmacionMerma.Name = "lblConfirmacionMerma";
            this.lblConfirmacionMerma.Size = new System.Drawing.Size(440, 85);
            this.lblConfirmacionMerma.Text = "";

            // pnlListado
            this.pnlListado.Controls.Add(this.dgvCajasMerma);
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
            this.lblTablaTitulo.Text = "INVENTARIO PARA INSPECCIÓN DE CALIDAD (CLIC PARA SELECCIONAR)";

            // dgvCajasMerma
            this.dgvCajasMerma.AllowUserToAddRows = false;
            this.dgvCajasMerma.AllowUserToDeleteRows = false;
            this.dgvCajasMerma.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCajasMerma.BackgroundColor = System.Drawing.Color.FromArgb(24, 32, 44);
            this.dgvCajasMerma.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCajasMerma.ColumnHeadersHeight = 38;
            this.dgvCajasMerma.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCajasMerma.EnableHeadersVisualStyles = false;
            this.dgvCajasMerma.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dgvCajasMerma.Location = new System.Drawing.Point(18, 46);
            this.dgvCajasMerma.Name = "dgvCajasMerma";
            this.dgvCajasMerma.ReadOnly = true;
            this.dgvCajasMerma.RowHeadersVisible = false;
            this.dgvCajasMerma.RowTemplate.Height = 32;
            this.dgvCajasMerma.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCajasMerma.Size = new System.Drawing.Size(646, 475);
            this.dgvCajasMerma.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCajasMerma_CellClick);

            // UcReporteMerma
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 24, 32);
            this.Controls.Add(this.pnlListado);
            this.Controls.Add(this.pnlFormulario);
            this.Name = "UcReporteMerma";
            this.Size = new System.Drawing.Size(1144, 526);
            this.pnlFormulario.ResumeLayout(false);
            this.pnlFormulario.PerformLayout();
            this.pnlListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCajasMerma)).EndInit();
            this.ResumeLayout(false);
        }
    }
}