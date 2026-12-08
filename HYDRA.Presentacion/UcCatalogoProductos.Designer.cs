namespace HYDRA.Presentacion
{
    partial class UcCatalogoProductos
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.Label lblTituloModulo;
        private System.Windows.Forms.Label lblModoEdicion;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombreProducto;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Label lblPrecioCosto;
        private System.Windows.Forms.NumericUpDown nudPrecioCosto;
        private System.Windows.Forms.Label lblStockMinimo;
        private System.Windows.Forms.NumericUpDown nudStockMinimo;
        private System.Windows.Forms.Label lblEstatus;
        private System.Windows.Forms.ComboBox cmbEstatusProducto;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Button btnGuardarProducto;
        private System.Windows.Forms.Button btnNuevoLimpiar;
        private System.Windows.Forms.Label lblMensajeCatalogo;
        private System.Windows.Forms.Panel pnlListado;
        private System.Windows.Forms.Panel pnlFiltroTabla;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscarProducto;
        private System.Windows.Forms.DataGridView dgvCatalogoProductos;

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
            this.lblModoEdicion = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombreProducto = new System.Windows.Forms.TextBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblPrecioCosto = new System.Windows.Forms.Label();
            this.nudPrecioCosto = new System.Windows.Forms.NumericUpDown();
            this.lblStockMinimo = new System.Windows.Forms.Label();
            this.nudStockMinimo = new System.Windows.Forms.NumericUpDown();
            this.lblEstatus = new System.Windows.Forms.Label();
            this.cmbEstatusProducto = new System.Windows.Forms.ComboBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.btnGuardarProducto = new System.Windows.Forms.Button();
            this.btnNuevoLimpiar = new System.Windows.Forms.Button();
            this.lblMensajeCatalogo = new System.Windows.Forms.Label();
            this.pnlListado = new System.Windows.Forms.Panel();
            this.pnlFiltroTabla = new System.Windows.Forms.Panel();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscarProducto = new System.Windows.Forms.TextBox();
            this.dgvCatalogoProductos = new System.Windows.Forms.DataGridView();
            this.pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecioCosto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStockMinimo)).BeginInit();
            this.pnlListado.SuspendLayout();
            this.pnlFiltroTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCatalogoProductos)).BeginInit();
            this.SuspendLayout();

            // pnlFormulario
            this.pnlFormulario.BackColor = System.Drawing.Color.FromArgb(24, 32, 44);
            this.pnlFormulario.Controls.Add(this.lblMensajeCatalogo);
            this.pnlFormulario.Controls.Add(this.btnNuevoLimpiar);
            this.pnlFormulario.Controls.Add(this.btnGuardarProducto);
            this.pnlFormulario.Controls.Add(this.txtDescripcion);
            this.pnlFormulario.Controls.Add(this.lblDescripcion);
            this.pnlFormulario.Controls.Add(this.cmbEstatusProducto);
            this.pnlFormulario.Controls.Add(this.lblEstatus);
            this.pnlFormulario.Controls.Add(this.nudStockMinimo);
            this.pnlFormulario.Controls.Add(this.lblStockMinimo);
            this.pnlFormulario.Controls.Add(this.nudPrecioCosto);
            this.pnlFormulario.Controls.Add(this.lblPrecioCosto);
            this.pnlFormulario.Controls.Add(this.cmbCategoria);
            this.pnlFormulario.Controls.Add(this.lblCategoria);
            this.pnlFormulario.Controls.Add(this.txtNombreProducto);
            this.pnlFormulario.Controls.Add(this.lblNombre);
            this.pnlFormulario.Controls.Add(this.lblModoEdicion);
            this.pnlFormulario.Controls.Add(this.lblTituloModulo);
            this.pnlFormulario.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFormulario.Location = new System.Drawing.Point(0, 0);
            this.pnlFormulario.Name = "pnlFormulario";
            this.pnlFormulario.Size = new System.Drawing.Size(475, 526);

            // lblTituloModulo
            this.lblTituloModulo.AutoSize = true;
            this.lblTituloModulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTituloModulo.ForeColor = System.Drawing.Color.FromArgb(0, 229, 255);
            this.lblTituloModulo.Location = new System.Drawing.Point(15, 8);
            this.lblTituloModulo.Name = "lblTituloModulo";
            this.lblTituloModulo.Text = "CATÁLOGO MAESTRO DE PRODUCTOS";

            // lblModoEdicion
            this.lblModoEdicion.AutoSize = true;
            this.lblModoEdicion.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblModoEdicion.ForeColor = System.Drawing.Color.FromArgb(105, 240, 174);
            this.lblModoEdicion.Location = new System.Drawing.Point(15, 36);
            this.lblModoEdicion.Name = "lblModoEdicion";
            this.lblModoEdicion.Text = "Modo: Nuevo Producto";

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNombre.ForeColor = System.Drawing.Color.White;
            this.lblNombre.Location = new System.Drawing.Point(15, 60);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Text = "Nombre del Producto:";

            // txtNombreProducto
            this.txtNombreProducto.BackColor = System.Drawing.Color.FromArgb(13, 17, 23);
            this.txtNombreProducto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNombreProducto.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtNombreProducto.ForeColor = System.Drawing.Color.White;
            this.txtNombreProducto.Location = new System.Drawing.Point(15, 82);
            this.txtNombreProducto.MaxLength = 100;
            this.txtNombreProducto.Name = "txtNombreProducto";
            this.txtNombreProducto.Size = new System.Drawing.Size(440, 30);

            // lblCategoria
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCategoria.ForeColor = System.Drawing.Color.White;
            this.lblCategoria.Location = new System.Drawing.Point(15, 118);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Text = "Categoría (Selecciona o escribe una nueva):";

            // cmbCategoria
            this.cmbCategoria.BackColor = System.Drawing.Color.FromArgb(30, 39, 50);
            this.cmbCategoria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategoria.Font = new System.Drawing.Font("Segoe UI", 12.5F);
            this.cmbCategoria.ForeColor = System.Drawing.Color.White;
            this.cmbCategoria.Items.AddRange(new object[] {
                "Electrónica",
                "Hogar y Cocina",
                "Ferretería y Herramientas",
                "Papelería y Oficina",
                "Belleza y Cuidado Personal",
                "Juguetes y Novedades",
                "Accesorios y Moda",
                "Temporada y Decoración",
                "Mascotas",
                "General"
            });
            this.cmbCategoria.Location = new System.Drawing.Point(15, 140);
            this.cmbCategoria.MaxLength = 50;
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(440, 29);

            // lblPrecioCosto
            this.lblPrecioCosto.AutoSize = true;
            this.lblPrecioCosto.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblPrecioCosto.ForeColor = System.Drawing.Color.White;
            this.lblPrecioCosto.Location = new System.Drawing.Point(15, 176);
            this.lblPrecioCosto.Name = "lblPrecioCosto";
            this.lblPrecioCosto.Text = "Precio Costo ($):";

            // nudPrecioCosto
            this.nudPrecioCosto.BackColor = System.Drawing.Color.FromArgb(30, 39, 50);
            this.nudPrecioCosto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudPrecioCosto.DecimalPlaces = 2;
            this.nudPrecioCosto.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.nudPrecioCosto.ForeColor = System.Drawing.Color.White;
            this.nudPrecioCosto.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudPrecioCosto.Location = new System.Drawing.Point(15, 198);
            this.nudPrecioCosto.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.nudPrecioCosto.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudPrecioCosto.Name = "nudPrecioCosto";
            this.nudPrecioCosto.Size = new System.Drawing.Size(140, 30);
            this.nudPrecioCosto.Value = new decimal(new int[] { 150, 0, 0, 0 });

            // lblStockMinimo
            this.lblStockMinimo.AutoSize = true;
            this.lblStockMinimo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblStockMinimo.ForeColor = System.Drawing.Color.White;
            this.lblStockMinimo.Location = new System.Drawing.Point(168, 176);
            this.lblStockMinimo.Name = "lblStockMinimo";
            this.lblStockMinimo.Text = "Stock Mín.:";

            // nudStockMinimo
            this.nudStockMinimo.BackColor = System.Drawing.Color.FromArgb(30, 39, 50);
            this.nudStockMinimo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudStockMinimo.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.nudStockMinimo.ForeColor = System.Drawing.Color.White;
            this.nudStockMinimo.Location = new System.Drawing.Point(168, 198);
            this.nudStockMinimo.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudStockMinimo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudStockMinimo.Name = "nudStockMinimo";
            this.nudStockMinimo.Size = new System.Drawing.Size(125, 30);
            this.nudStockMinimo.Value = new decimal(new int[] { 5, 0, 0, 0 });

            // lblEstatus
            this.lblEstatus.AutoSize = true;
            this.lblEstatus.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblEstatus.ForeColor = System.Drawing.Color.White;
            this.lblEstatus.Location = new System.Drawing.Point(306, 176);
            this.lblEstatus.Name = "lblEstatus";
            this.lblEstatus.Text = "Estatus:";

            // cmbEstatusProducto
            this.cmbEstatusProducto.BackColor = System.Drawing.Color.FromArgb(30, 39, 50);
            this.cmbEstatusProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstatusProducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbEstatusProducto.Font = new System.Drawing.Font("Segoe UI", 12.5F);
            this.cmbEstatusProducto.ForeColor = System.Drawing.Color.White;
            this.cmbEstatusProducto.Items.AddRange(new object[] { "Activo", "Inactivo" });
            this.cmbEstatusProducto.Location = new System.Drawing.Point(306, 198);
            this.cmbEstatusProducto.Name = "cmbEstatusProducto";
            this.cmbEstatusProducto.Size = new System.Drawing.Size(149, 29);

            // lblDescripcion
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDescripcion.ForeColor = System.Drawing.Color.White;
            this.lblDescripcion.Location = new System.Drawing.Point(15, 236);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Text = "Descripción (Tamaño, color, variantes):";

            // txtDescripcion
            this.txtDescripcion.BackColor = System.Drawing.Color.FromArgb(13, 17, 23);
            this.txtDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDescripcion.ForeColor = System.Drawing.Color.White;
            this.txtDescripcion.Location = new System.Drawing.Point(15, 258);
            this.txtDescripcion.MaxLength = 250;
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(440, 56);

            // btnGuardarProducto
            this.btnGuardarProducto.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.btnGuardarProducto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarProducto.FlatAppearance.BorderSize = 0;
            this.btnGuardarProducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarProducto.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.btnGuardarProducto.ForeColor = System.Drawing.Color.White;
            this.btnGuardarProducto.Location = new System.Drawing.Point(15, 324);
            this.btnGuardarProducto.Name = "btnGuardarProducto";
            this.btnGuardarProducto.Size = new System.Drawing.Size(440, 46);
            this.btnGuardarProducto.Text = "Guardar Producto";
            this.btnGuardarProducto.UseVisualStyleBackColor = false;
            this.btnGuardarProducto.Click += new System.EventHandler(this.btnGuardarProducto_Click);

            // btnNuevoLimpiar
            this.btnNuevoLimpiar.BackColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.btnNuevoLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevoLimpiar.FlatAppearance.BorderSize = 0;
            this.btnNuevoLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoLimpiar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnNuevoLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnNuevoLimpiar.Location = new System.Drawing.Point(15, 378);
            this.btnNuevoLimpiar.Name = "btnNuevoLimpiar";
            this.btnNuevoLimpiar.Size = new System.Drawing.Size(440, 38);
            this.btnNuevoLimpiar.Text = "Limpiar / Nuevo Producto";
            this.btnNuevoLimpiar.UseVisualStyleBackColor = false;
            this.btnNuevoLimpiar.Click += new System.EventHandler(this.btnNuevoLimpiar_Click);

            // lblMensajeCatalogo
            this.lblMensajeCatalogo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblMensajeCatalogo.ForeColor = System.Drawing.Color.FromArgb(105, 240, 174);
            this.lblMensajeCatalogo.Location = new System.Drawing.Point(15, 424);
            this.lblMensajeCatalogo.Name = "lblMensajeCatalogo";
            this.lblMensajeCatalogo.Size = new System.Drawing.Size(440, 92);
            this.lblMensajeCatalogo.Text = "";

            // pnlListado
            this.pnlListado.Controls.Add(this.dgvCatalogoProductos);
            this.pnlListado.Controls.Add(this.pnlFiltroTabla);
            this.pnlListado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlListado.Location = new System.Drawing.Point(475, 0);
            this.pnlListado.Name = "pnlListado";
            this.pnlListado.Padding = new System.Windows.Forms.Padding(18, 12, 5, 5);
            this.pnlListado.Size = new System.Drawing.Size(669, 526);

            // pnlFiltroTabla
            this.pnlFiltroTabla.Controls.Add(this.txtBuscarProducto);
            this.pnlFiltroTabla.Controls.Add(this.lblBuscar);
            this.pnlFiltroTabla.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltroTabla.Location = new System.Drawing.Point(18, 12);
            this.pnlFiltroTabla.Name = "pnlFiltroTabla";
            this.pnlFiltroTabla.Size = new System.Drawing.Size(646, 46);

            // lblBuscar
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.White;
            this.lblBuscar.Location = new System.Drawing.Point(0, 8);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Text = "Filtrar Catálogo (Clic en fila para editar):";

            // txtBuscarProducto
            this.txtBuscarProducto.BackColor = System.Drawing.Color.FromArgb(13, 17, 23);
            this.txtBuscarProducto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscarProducto.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtBuscarProducto.ForeColor = System.Drawing.Color.FromArgb(0, 229, 255);
            this.txtBuscarProducto.Location = new System.Drawing.Point(345, 5);
            this.txtBuscarProducto.Name = "txtBuscarProducto";
            this.txtBuscarProducto.Size = new System.Drawing.Size(300, 29);
            this.txtBuscarProducto.TextChanged += new System.EventHandler(this.txtBuscarProducto_TextChanged);

            // dgvCatalogoProductos
            this.dgvCatalogoProductos.AllowUserToAddRows = false;
            this.dgvCatalogoProductos.AllowUserToDeleteRows = false;
            this.dgvCatalogoProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCatalogoProductos.BackgroundColor = System.Drawing.Color.FromArgb(24, 32, 44);
            this.dgvCatalogoProductos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCatalogoProductos.ColumnHeadersHeight = 38;
            this.dgvCatalogoProductos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCatalogoProductos.EnableHeadersVisualStyles = false;
            this.dgvCatalogoProductos.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dgvCatalogoProductos.Location = new System.Drawing.Point(18, 58);
            this.dgvCatalogoProductos.Name = "dgvCatalogoProductos";
            this.dgvCatalogoProductos.ReadOnly = true;
            this.dgvCatalogoProductos.RowHeadersVisible = false;
            this.dgvCatalogoProductos.RowTemplate.Height = 32;
            this.dgvCatalogoProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCatalogoProductos.Size = new System.Drawing.Size(646, 463);
            this.dgvCatalogoProductos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCatalogoProductos_CellClick);
            this.dgvCatalogoProductos.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCatalogoProductos_CellFormatting);

            // UcCatalogoProductos
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 24, 32);
            this.Controls.Add(this.pnlListado);
            this.Controls.Add(this.pnlFormulario);
            this.Name = "UcCatalogoProductos";
            this.Size = new System.Drawing.Size(1144, 526);
            this.pnlFormulario.ResumeLayout(false);
            this.pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecioCosto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStockMinimo)).EndInit();
            this.pnlListado.ResumeLayout(false);
            this.pnlFiltroTabla.ResumeLayout(false);
            this.pnlFiltroTabla.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCatalogoProductos)).EndInit();
            this.ResumeLayout(false);
        }
    }
}