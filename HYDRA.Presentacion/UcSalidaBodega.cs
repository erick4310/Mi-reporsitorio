using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using HYDRA.Datos;
using HYDRA.Entidades;

namespace HYDRA.Presentacion
{
    public partial class UcSalidaBodega : UserControl
    {
        private readonly Usuario _usuarioActual;
        private readonly CajaDAO _cajaDao = new CajaDAO();

        public UcSalidaBodega(Usuario usuario)
        {
            InitializeComponent();
            _usuarioActual = usuario;
            EstilizarTabla();
            cmbNuevoEstatus.SelectedIndex = 0; // "Vendido" por defecto
            RefrescarTabla();
            txtCodigoBarrasSalida.Focus();
        }

        private void EstilizarTabla()
        {
            dgvCajasSalida.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 17, 23);
            dgvCajasSalida.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(41, 182, 246);
            dgvCajasSalida.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvCajasSalida.DefaultCellStyle.BackColor = Color.FromArgb(30, 39, 50);
            dgvCajasSalida.DefaultCellStyle.ForeColor = Color.White;
            dgvCajasSalida.DefaultCellStyle.SelectionBackColor = Color.FromArgb(2, 136, 209);
            dgvCajasSalida.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void RefrescarTabla()
        {
            dgvCajasSalida.DataSource = _cajaDao.ListarCajasParaSalida();
        }

        private void dgvCajasSalida_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCajasSalida.Rows[e.RowIndex].Cells["Código Caja"].Value != null)
            {
                txtCodigoBarrasSalida.Text = dgvCajasSalida.Rows[e.RowIndex].Cells["Código Caja"].Value.ToString();
                txtCodigoBarrasSalida.Focus();
            }
        }

        private void txtCodigoBarrasSalida_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                registrarSalidaCaja(txtCodigoBarrasSalida.Text);
            }
        }

        private void btnRegistrarSalida_Click(object sender, EventArgs e)
        {
            registrarSalidaCaja(txtCodigoBarrasSalida.Text);
        }

        // Método mapeado a sd Salida de Caja y Alerta Asíncrona de Stock Mínimo
        private void registrarSalidaCaja(string codigoBarras)
        {
            lblConfirmacionSalida.Text = string.Empty;
            pnlAlertaStock.Visible = false;

            if (string.IsNullOrWhiteSpace(codigoBarras))
            {
                lblConfirmacionSalida.ForeColor = Color.FromArgb(255, 82, 82);
                lblConfirmacionSalida.Text = "Error: Escanea o selecciona el código de una caja.";
                txtCodigoBarrasSalida.Focus();
                return;
            }

            try
            {
                btnRegistrarSalida.Enabled = false;
                string destino = cmbNuevoEstatus.SelectedItem.ToString();

                ResultadoSalida resultado = _cajaDao.RegistrarSalida(codigoBarras.Trim(), destino, _usuarioActual.IdUsuario);

                if (resultado.StockBajo)
                {
                    alertaStockMinimo(resultado);
                }

                confirmarSalida(resultado);
            }
            catch (Exception ex)
            {
                SystemSounds.Hand.Play();
                lblConfirmacionSalida.ForeColor = Color.FromArgb(255, 82, 82);
                lblConfirmacionSalida.Text = "Error: " + ex.Message;
            }
            finally
            {
                btnRegistrarSalida.Enabled = true;
            }
        }

        private void alertaStockMinimo(ResultadoSalida resultado)
        {
            SystemSounds.Exclamation.Play();
            lblAlertaStock.Text = $"⚠ ALERTA STOCK MÍNIMO: REABASTECER\n" +
                                  $"{resultado.NombreProducto}\n" +
                                  $"Cajas restantes en bodega: {resultado.CajasRestantesBodega} (Mínimo: {resultado.StockMinimo})";
            pnlAlertaStock.Visible = true;
        }

        private void confirmarSalida(ResultadoSalida resultado)
        {
            lblConfirmacionSalida.ForeColor = Color.FromArgb(105, 240, 174);
            lblConfirmacionSalida.Text = $"✔ Salida registrada ({resultado.IdCaja}) -> Estatus: {resultado.NuevoEstatus}\n" +
                                         $"Folio: {resultado.FolioMovimiento} | Restantes en Bodega: {resultado.CajasRestantesBodega}";
            txtCodigoBarrasSalida.Clear();
            txtCodigoBarrasSalida.Focus();
            RefrescarTabla();
        }
    }
}