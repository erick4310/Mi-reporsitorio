using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using HYDRA.Datos;
using HYDRA.Entidades;

namespace HYDRA.Presentacion
{
    public partial class UcReporteMerma : UserControl
    {
        private readonly Usuario _usuarioActual;
        private readonly MermaDAO _mermaDao = new MermaDAO();

        public UcReporteMerma(Usuario usuario)
        {
            InitializeComponent();
            _usuarioActual = usuario;
            EstilizarTabla();
            cmbMotivoDefecto.SelectedIndex = 0;
            RefrescarTabla();
            txtCodigoBarrasMerma.Focus();
        }

        private void EstilizarTabla()
        {
            dgvCajasMerma.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 17, 23);
            dgvCajasMerma.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(255, 82, 82);
            dgvCajasMerma.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvCajasMerma.DefaultCellStyle.BackColor = Color.FromArgb(30, 39, 50);
            dgvCajasMerma.DefaultCellStyle.ForeColor = Color.White;
            dgvCajasMerma.DefaultCellStyle.SelectionBackColor = Color.FromArgb(211, 47, 47);
            dgvCajasMerma.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void RefrescarTabla()
        {
            dgvCajasMerma.DataSource = _mermaDao.ListarCajasParaInspeccion();
        }

        private void dgvCajasMerma_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCajasMerma.Rows[e.RowIndex].Cells["Código Caja"].Value != null)
            {
                txtCodigoBarrasMerma.Text = dgvCajasMerma.Rows[e.RowIndex].Cells["Código Caja"].Value.ToString();
                txtObservacion.Focus();
            }
        }

        private void btnReportarMerma_Click(object sender, EventArgs e)
        {
            reportarCajaDanada(txtCodigoBarrasMerma.Text, cmbMotivoDefecto.Text, txtObservacion.Text);
        }

        // Método mapeado a sd Reporte de Merma y Bloqueo de Caja Dañada
        private void reportarCajaDanada(string codigoBarras, string motivo, string observacion)
        {
            lblConfirmacionMerma.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(codigoBarras))
            {
                lblConfirmacionMerma.ForeColor = Color.FromArgb(255, 82, 82);
                lblConfirmacionMerma.Text = "Error: Escanea o selecciona la caja dañada.";
                txtCodigoBarrasMerma.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(observacion))
            {
                lblConfirmacionMerma.ForeColor = Color.FromArgb(255, 82, 82);
                lblConfirmacionMerma.Text = "Error (CA-05.2): Debes escribir una observación que justifique el bloqueo.";
                txtObservacion.Focus();
                return;
            }

            try
            {
                btnReportarMerma.Enabled = false;

                Merma nuevaMerma = new Merma
                {
                    IdCaja = codigoBarras.Trim(),
                    MotivoDefecto = motivo.Trim(),
                    Observacion = observacion.Trim(),
                    IdUsuario = _usuarioActual.IdUsuario
                };

                string folioMovimiento = _mermaDao.ReportarCajaDanada(nuevaMerma);
                confirmarReporteMerma(nuevaMerma.IdCaja, folioMovimiento);
            }
            catch (Exception ex)
            {
                SystemSounds.Hand.Play();
                lblConfirmacionMerma.ForeColor = Color.FromArgb(255, 82, 82);
                lblConfirmacionMerma.Text = "Error: " + ex.Message;
            }
            finally
            {
                btnReportarMerma.Enabled = true;
            }
        }

        private void confirmarReporteMerma(string idCaja, string folioMovimiento)
        {
            SystemSounds.Exclamation.Play();
            lblConfirmacionMerma.ForeColor = Color.FromArgb(255, 213, 79);
            lblConfirmacionMerma.Text = $"⚠ NOTIFICACIÓN: CAJA BLOQUEADA ({idCaja})\n" +
                                         $"Estatus actualizado a: Dañado | Folio: {folioMovimiento}";
            txtCodigoBarrasMerma.Clear();
            txtObservacion.Clear();
            txtCodigoBarrasMerma.Focus();
            RefrescarTabla();
        }
    }
}