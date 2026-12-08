using System;
using System.Drawing;
using System.Windows.Forms;
using HYDRA.Datos;
using HYDRA.Entidades;

namespace HYDRA.Presentacion
{
    public partial class UcCatalogoProductos : UserControl
    {
        private readonly Usuario _usuarioActual;
        private readonly ProductoDAO _productoDao = new ProductoDAO();
        private int _idProductoSeleccionado = 0;

        public UcCatalogoProductos(Usuario usuario)
        {
            InitializeComponent();
            _usuarioActual = usuario;
            EstilizarTabla();
            LimpiarFormulario();
            RefrescarTabla();
        }

        private void EstilizarTabla()
        {
            dgvCatalogoProductos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 17, 23);
            dgvCatalogoProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(0, 229, 255);
            dgvCatalogoProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgvCatalogoProductos.DefaultCellStyle.BackColor = Color.FromArgb(30, 39, 50);
            dgvCatalogoProductos.DefaultCellStyle.ForeColor = Color.White;
            dgvCatalogoProductos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
            dgvCatalogoProductos.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void RefrescarTabla()
        {
            dgvCatalogoProductos.DataSource = _productoDao.ListarProductosCatalogo(txtBuscarProducto.Text);
        }

        private void LimpiarFormulario()
        {
            _idProductoSeleccionado = 0;
            lblModoEdicion.ForeColor = Color.FromArgb(105, 240, 174);
            lblModoEdicion.Text = "Modo: Nuevo Producto";
            txtNombreProducto.Clear();
            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;
            nudPrecioCosto.Value = 150.00M;
            nudStockMinimo.Value = 5;
            cmbEstatusProducto.SelectedIndex = 0;
            txtDescripcion.Clear();
            btnGuardarProducto.Text = "Guardar Producto";
            txtNombreProducto.Focus();
        }

        private void btnNuevoLimpiar_Click(object sender, EventArgs e)
        {
            lblMensajeCatalogo.Text = string.Empty;
            LimpiarFormulario();
        }

        private void btnGuardarProducto_Click(object sender, EventArgs e)
        {
            lblMensajeCatalogo.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(txtNombreProducto.Text))
            {
                lblMensajeCatalogo.ForeColor = Color.FromArgb(255, 82, 82);
                lblMensajeCatalogo.Text = "Error: El nombre del producto es obligatorio.";
                txtNombreProducto.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbCategoria.Text))
            {
                lblMensajeCatalogo.ForeColor = Color.FromArgb(255, 82, 82);
                lblMensajeCatalogo.Text = "Error: La categoría del producto es obligatoria.";
                cmbCategoria.Focus();
                return;
            }

            try
            {
                btnGuardarProducto.Enabled = false;

                Producto prod = new Producto
                {
                    IdProducto = _idProductoSeleccionado,
                    NombreProducto = txtNombreProducto.Text.Trim(),
                    Categoria = cmbCategoria.Text.Trim(),
                    PrecioCosto = nudPrecioCosto.Value,
                    StockMinimo = Convert.ToInt32(nudStockMinimo.Value),
                    Descripcion = txtDescripcion.Text.Trim(),
                    EstatusProducto = cmbEstatusProducto.SelectedItem.ToString()
                };

                bool esNuevo = (_idProductoSeleccionado == 0);
                _productoDao.GuardarProducto(prod);

                lblMensajeCatalogo.ForeColor = Color.FromArgb(105, 240, 174);
                lblMensajeCatalogo.Text = esNuevo
                    ? $"✔ Producto '{prod.NombreProducto}' agregado al catálogo."
                    : $"✔ Producto ID #{prod.IdProducto} actualizado correctamente.";

                LimpiarFormulario();
                RefrescarTabla();
            }
            catch (Exception ex)
            {
                lblMensajeCatalogo.ForeColor = Color.FromArgb(255, 82, 82);
                lblMensajeCatalogo.Text = "Error: " + ex.Message;
            }
            finally
            {
                btnGuardarProducto.Enabled = true;
            }
        }

        private void dgvCatalogoProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCatalogoProductos.Rows[e.RowIndex].Cells["ID"].Value != null)
            {
                DataGridViewRow fila = dgvCatalogoProductos.Rows[e.RowIndex];
                _idProductoSeleccionado = Convert.ToInt32(fila.Cells["ID"].Value);

                lblModoEdicion.ForeColor = Color.FromArgb(255, 213, 79);
                lblModoEdicion.Text = $"Modo: Editando Producto ID #{_idProductoSeleccionado}";
                txtNombreProducto.Text = fila.Cells["Producto"].Value.ToString();
                cmbCategoria.Text = fila.Cells["Categoría"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripción"].Value?.ToString() ?? string.Empty;
                nudPrecioCosto.Value = Convert.ToDecimal(fila.Cells["Precio Costo"].Value);
                nudStockMinimo.Value = Convert.ToDecimal(fila.Cells["Stock Mínimo"].Value);
                cmbEstatusProducto.SelectedItem = fila.Cells["Estatus"].Value.ToString();
                btnGuardarProducto.Text = "Actualizar Producto";
                lblMensajeCatalogo.Text = string.Empty;
            }
        }

        private void txtBuscarProducto_TextChanged(object sender, EventArgs e)
        {
            RefrescarTabla();
        }

        private void dgvCatalogoProductos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvCatalogoProductos.Columns[e.ColumnIndex].Name == "Estatus" && e.Value != null)
            {
                if (e.Value.ToString() == "Inactivo")
                {
                    e.CellStyle.BackColor = Color.FromArgb(183, 28, 28);
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(105, 240, 174);
                    e.CellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                }
            }
        }
    }
}