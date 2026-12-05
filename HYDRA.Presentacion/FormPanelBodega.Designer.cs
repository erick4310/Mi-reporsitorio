namespace HYDRA.Presentacion
{
    partial class FormPanelBodega
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblUsuarioActivo;
        private System.Windows.Forms.Button btnRespaldoBD;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Panel pnlNavegacion;
        private System.Windows.Forms.Button btnNavEntrada;
        private System.Windows.Forms.Button btnNavSalida;
        private System.Windows.Forms.Button btnNavMerma;
        private System.Windows.Forms.Button btnNavProductos;
        private System.Windows.Forms.Panel pnlContenedorModulos;
        private System.Windows.Forms.Label lblBienvenidaModulo;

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
            this.lblUsuarioActivo = new System.Windows.Forms.Label();
            this.btnRespaldoBD = new System.Windows.Forms.Button();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.pnlNavegacion = new System.Windows.Forms.Panel();
            this.btnNavEntrada = new System.Windows.Forms.Button();
            this.btnNavSalida = new System.Windows.Forms.Button();
            this.btnNavMerma = new System.Windows.Forms.Button();
            this.btnNavProductos = new System.Windows.Forms.Button();
            this.pnlContenedorModulos = new System.Windows.Forms.Panel();
            this.lblBienvenidaModulo = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlNavegacion.SuspendLayout();
            this.pnlContenedorModulos.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(13, 17, 23);
            this.pnlHeader.Controls.Add(this.btnCerrarSesion);
            this.pnlHeader.Controls.Add(this.btnRespaldoBD);
            this.pnlHeader.Controls.Add(this.lblUsuarioActivo);
            this.pnlHeader.Controls.Add(this.lblMarca);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1184, 70);

            // lblMarca
            this.lblMarca.AutoSize = true;
            this.lblMarca.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblMarca.ForeColor = System.Drawing.Color.FromArgb(0, 229, 255);
            this.lblMarca.Location = new System.Drawing.Point(20, 16);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(220, 37);
            this.lblMarca.Text = "HYDRA | ALMACÉN";

            // lblUsuarioActivo
            this.lblUsuarioActivo.AutoSize = true;
            this.lblUsuarioActivo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUsuarioActivo.ForeColor = System.Drawing.Color.LightGray;
            this.lblUsuarioActivo.Location = new System.Drawing.Point(290, 24);
            this.lblUsuarioActivo.Name = "lblUsuarioActivo";
            this.lblUsuarioActivo.Size = new System.Drawing.Size(200, 21);
            this.lblUsuarioActivo.Text = "Operador: -- | Rol: --";

            // btnRespaldoBD (RF-09)
            this.btnRespaldoBD.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRespaldoBD.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnRespaldoBD.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRespaldoBD.FlatAppearance.BorderSize = 0;
            this.btnRespaldoBD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRespaldoBD.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRespaldoBD.ForeColor = System.Drawing.Color.White;
            this.btnRespaldoBD.Location = new System.Drawing.Point(820, 14);
            this.btnRespaldoBD.Name = "btnRespaldoBD";
            this.btnRespaldoBD.Size = new System.Drawing.Size(205, 42);
            this.btnRespaldoBD.Text = "Respaldar BD (1 Clic)";
            this.btnRespaldoBD.UseVisualStyleBackColor = false;
            this.btnRespaldoBD.Click += new System.EventHandler(this.btnRespaldoBD_Click);

            // btnCerrarSesion
            this.btnCerrarSesion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrarSesion.BackColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.btnCerrarSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarSesion.FlatAppearance.BorderSize = 0;
            this.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarSesion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.White;
            this.btnCerrarSesion.Location = new System.Drawing.Point(1038, 14);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(130, 42);
            this.btnCerrarSesion.Text = "Cerrar Sesión";
            this.btnCerrarSesion.UseVisualStyleBackColor = false;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);

            // pnlNavegacion (Botones 18pt legibles a 1m - RF-10)
            this.pnlNavegacion.BackColor = System.Drawing.Color.FromArgb(24, 32, 44);
            this.pnlNavegacion.Controls.Add(this.btnNavProductos);
            this.pnlNavegacion.Controls.Add(this.btnNavMerma);
            this.pnlNavegacion.Controls.Add(this.btnNavSalida);
            this.pnlNavegacion.Controls.Add(this.btnNavEntrada);
            this.pnlNavegacion.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNavegacion.Location = new System.Drawing.Point(0, 70);
            this.pnlNavegacion.Name = "pnlNavegacion";
            this.pnlNavegacion.Size = new System.Drawing.Size(1184, 85);

            // btnNavEntrada
            this.btnNavEntrada.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.btnNavEntrada.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavEntrada.FlatAppearance.BorderSize = 0;
            this.btnNavEntrada.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavEntrada.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnNavEntrada.ForeColor = System.Drawing.Color.White;
            this.btnNavEntrada.Location = new System.Drawing.Point(20, 12);
            this.btnNavEntrada.Name = "btnNavEntrada";
            this.btnNavEntrada.Size = new System.Drawing.Size(270, 60);
            this.btnNavEntrada.Text = "1. ENTRADA CAJA";
            this.btnNavEntrada.UseVisualStyleBackColor = false;
            this.btnNavEntrada.Click += new System.EventHandler(this.btnNavEntrada_Click);

            // btnNavSalida
            this.btnNavSalida.BackColor = System.Drawing.Color.FromArgb(2, 136, 209);
            this.btnNavSalida.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavSalida.FlatAppearance.BorderSize = 0;
            this.btnNavSalida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSalida.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnNavSalida.ForeColor = System.Drawing.Color.White;
            this.btnNavSalida.Location = new System.Drawing.Point(305, 12);
            this.btnNavSalida.Name = "btnNavSalida";
            this.btnNavSalida.Size = new System.Drawing.Size(270, 60);
            this.btnNavSalida.Text = "2. SALIDA CAJA";
            this.btnNavSalida.UseVisualStyleBackColor = false;
            this.btnNavSalida.Click += new System.EventHandler(this.btnNavSalida_Click);

            // btnNavMerma
            this.btnNavMerma.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
            this.btnNavMerma.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavMerma.FlatAppearance.BorderSize = 0;
            this.btnNavMerma.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavMerma.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnNavMerma.ForeColor = System.Drawing.Color.White;
            this.btnNavMerma.Location = new System.Drawing.Point(590, 12);
            this.btnNavMerma.Name = "btnNavMerma";
            this.btnNavMerma.Size = new System.Drawing.Size(275, 60);
            this.btnNavMerma.Text = "3. REPORTAR MERMA";
            this.btnNavMerma.UseVisualStyleBackColor = false;
            this.btnNavMerma.Click += new System.EventHandler(this.btnNavMerma_Click);

            // btnNavProductos
            this.btnNavProductos.BackColor = System.Drawing.Color.FromArgb(69, 90, 100);
            this.btnNavProductos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavProductos.FlatAppearance.BorderSize = 0;
            this.btnNavProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavProductos.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnNavProductos.ForeColor = System.Drawing.Color.White;
            this.btnNavProductos.Location = new System.Drawing.Point(880, 12);
            this.btnNavProductos.Name = "btnNavProductos";
            this.btnNavProductos.Size = new System.Drawing.Size(284, 60);
            this.btnNavProductos.Text = "4. CATÁLOGO";
            this.btnNavProductos.UseVisualStyleBackColor = false;
            this.btnNavProductos.Click += new System.EventHandler(this.btnNavProductos_Click);

            // pnlContenedorModulos
            this.pnlContenedorModulos.BackColor = System.Drawing.Color.FromArgb(18, 24, 32);
            this.pnlContenedorModulos.Controls.Add(this.lblBienvenidaModulo);
            this.pnlContenedorModulos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenedorModulos.Location = new System.Drawing.Point(0, 155);
            this.pnlContenedorModulos.Name = "pnlContenedorModulos";
            this.pnlContenedorModulos.Padding = new System.Windows.Forms.Padding(20);
            this.pnlContenedorModulos.Size = new System.Drawing.Size(1184, 566);

            // lblBienvenidaModulo
            this.lblBienvenidaModulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBienvenidaModulo.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblBienvenidaModulo.ForeColor = System.Drawing.Color.Gray;
            this.lblBienvenidaModulo.Location = new System.Drawing.Point(20, 20);
            this.lblBienvenidaModulo.Name = "lblBienvenidaModulo";
            this.lblBienvenidaModulo.Size = new System.Drawing.Size(1144, 526);
            this.lblBienvenidaModulo.Text = "Selecciona una operación en la barra superior para comenzar.";
            this.lblBienvenidaModulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // FormPanelBodega
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 24, 32);
            this.ClientSize = new System.Drawing.Size(1184, 721);
            this.Controls.Add(this.pnlContenedorModulos);
            this.Controls.Add(this.pnlNavegacion);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(1024, 650);
            this.Name = "FormPanelBodega";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HYDRA - Panel Operativo de Bodega";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlNavegacion.ResumeLayout(false);
            this.pnlContenedorModulos.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}