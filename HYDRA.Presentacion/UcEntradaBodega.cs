using System;
using System.Drawing;
using System.Windows.Forms;
using HYDRA.Datos;
using HYDRA.Entidades;

namespace HYDRA.Presentacion
{
    public partial class UcEntradaBodega : UserControl
    {
        private readonly Usuario _usuarioActual;
        private readonly CajaDAO _cajaDao = new CajaDAO();

        public UcEntradaBodega(Usuario usuario)
        {
            InitializeComponent();
            _usuarioActual = usuario;
            EstilizarTabla();
            CargarDatosIniciales();
        }

        private void EstilizarTabla()
        {
            dgvCajasBodega.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 17, 23);
            dgvCajasBodega.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(0, 229, 255);
            dgvCajasBodega.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvCajasBodega.DefaultCellStyle.BackColor = Color.FromArgb(30, 39, 50);
            dgvCajasBodega.DefaultCellStyle.ForeColor = Color.White;
            dgvCajasBodega.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
            dgvCajasBodega.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void CargarDatosIniciales()
        {
            try
            {
                cmbProducto.DataSource = _cajaDao.ObtenerProductosActivos();
                cmbProducto.DisplayMember = "Texto";
                cmbProducto.ValueMember = "Id";

                cmbProveedor.DataSource = _cajaDao.ObtenerProveedoresActivos();
                cmbProveedor.DisplayMember = "Texto";
                cmbProveedor.ValueMember = "Id";

                if (cmbPasillo.Items.Count > 0)
                    cmbPasillo.SelectedIndex = 0;

                PrepararSiguienteEscaneo();
                RefrescarTablaBodega();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar catálogos de entrada:\n" + ex.Message,
                                "HYDRA - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrepararSiguienteEscaneo()
        {
            txtCodigoBarras.Text = _cajaDao.SugerirSiguienteCodigoCaja();
            txtCodigoBarras.Focus();
            txtCodigoBarras.SelectAll();
        }

        private void RefrescarTablaBodega()
        {
            dgvCajasBodega.DataSource = _cajaDao.ListarCajasEnBodega();
        }

        private void txtCodigoBarras_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Si conectan un escáner USB o app móvil, dispara Enter automáticamente
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                escanearCajaEntrada(txtCodigoBarras.Text, cmbPasillo.Text);
            }
        }

        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            escanearCajaEntrada(txtCodigoBarras.Text, cmbPasillo.Text);
        }

        // Método mapeado directamente al diagrama sd Registro de Entrada de Caja a Bodega
        private void escanearCajaEntrada(string codigoBarras, string pasillo)
        {
            lblConfirmacion.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(codigoBarras))
            {
                lblConfirmacion.ForeColor = Color.FromArgb(255, 82, 82);
                lblConfirmacion.Text = "Error: El código de caja es obligatorio.";
                txtCodigoBarras.Focus();
                return;
            }

            if (cmbProducto.SelectedValue == null || cmbProveedor.SelectedValue == null || string.IsNullOrWhiteSpace(pasillo))
            {
                lblConfirmacion.ForeColor = Color.FromArgb(255, 82, 82);
                lblConfirmacion.Text = "Error: Selecciona producto, proveedor y ubicación.";
                return;
            }

            try
            {
                btnRegistrarEntrada.Enabled = false;

                Caja nuevaCaja = new Caja
                {
                    IdCaja = codigoBarras.Trim(),
                    IdProducto = Convert.ToInt32(cmbProducto.SelectedValue),
                    IdProveedor = Convert.ToInt32(cmbProveedor.SelectedValue),
                    CantidadPiezas = Convert.ToInt32(nudCantidadPiezas.Value),
                    UbicacionPasillo = pasillo.Trim(),
                    NumeroPedimento = txtPedimento.Text,
                    Estatus = "Bodega"
                };

                string folioMovimiento = _cajaDao.RegistrarEntrada(nuevaCaja, _usuarioActual.IdUsuario);
                confirmarEntradaExitosa(nuevaCaja.IdCaja, folioMovimiento);
            }
            catch (Exception ex)
            {
                lblConfirmacion.ForeColor = Color.FromArgb(255, 82, 82);
                lblConfirmacion.Text = "Error: " + ex.Message;
            }
            finally
            {
                btnRegistrarEntrada.Enabled = true;
            }
        }

        private void confirmarEntradaExitosa(string idCaja, string folioMovimiento)
        {
            lblConfirmacion.ForeColor = Color.FromArgb(105, 240, 174);
            lblConfirmacion.Text = $"✔ Entrada registrada ({idCaja}) | Estatus: Bodega\nFolio generado: {folioMovimiento}";
            RefrescarTablaBodega();
            PrepararSiguienteEscaneo();
        }
    }
}