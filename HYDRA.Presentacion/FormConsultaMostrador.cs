using System;
using System.Drawing;
using System.Windows.Forms;
using HYDRA.Datos;
using HYDRA.Entidades;

namespace HYDRA.Presentacion
{
    public partial class FormConsultaMostrador : Form
    {
        private readonly Usuario _usuarioActual;
        private readonly MostradorDAO _mostradorDao = new MostradorDAO();
        public bool VolverALogin { get; private set; } = false;

        public FormConsultaMostrador(Usuario usuario)
        {
            InitializeComponent();
            _usuarioActual = usuario;
            lblVendedorActivo.Text = $"Vendedor: {_usuarioActual.NombreUsuario}  |  Rol: {_usuarioActual.Rol} (Solo Lectura)";
            EstilizarTablas();
            CargarConsultas();
            txtBuscar.Focus();
        }

        private void EstilizarTablas()
        {
            DataGridView[] tablas = { dgvProductosMostrador, dgvUbicacionCajas };
            foreach (DataGridView dgv in tablas)
            {
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 17, 23);
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(0, 229, 255);
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                dgv.DefaultCellStyle.BackColor = Color.FromArgb(30, 39, 50);
                dgv.DefaultCellStyle.ForeColor = Color.White;
                dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
                dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            }
        }

        private void CargarConsultas(int? idProductoFiltrado = null)
        {
            try
            {
                string texto = txtBuscar.Text;
                dgvProductosMostrador.DataSource = _mostradorDao.ConsultarDisponibilidadProductos(texto);
                dgvUbicacionCajas.DataSource = _mostradorDao.ConsultarUbicacionCajas(texto, idProductoFiltrado);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar existencias:\n" + ex.Message,
                                "HYDRA - Error de Consulta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarConsultas();
        }

        private void btnLimpiarFiltro_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            CargarConsultas();
            txtBuscar.Focus();
        }

        private void dgvProductosMostrador_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvProductosMostrador.Rows[e.RowIndex].Cells["ID"].Value != null)
            {
                int idProd = Convert.ToInt32(dgvProductosMostrador.Rows[e.RowIndex].Cells["ID"].Value);
                dgvUbicacionCajas.DataSource = _mostradorDao.ConsultarUbicacionCajas(txtBuscar.Text, idProd);
            }
        }

        private void dgvProductosMostrador_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvProductosMostrador.Columns[e.ColumnIndex].Name == "Disponibilidad" && e.Value != null)
            {
                string estado = e.Value.ToString();
                if (estado == "AGOTADO")
                {
                    e.CellStyle.BackColor = Color.FromArgb(183, 28, 28);
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                }
                else if (estado == "STOCK BAJO")
                {
                    e.CellStyle.BackColor = Color.FromArgb(245, 124, 0);
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(105, 240, 174);
                    e.CellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                }
            }
        }

        private void dgvUbicacionCajas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvUbicacionCajas.Columns[e.ColumnIndex].Name == "Estatus" && e.Value != null)
            {
                string estatus = e.Value.ToString();
                if (estatus == "Dañado")
                {
                    e.CellStyle.BackColor = Color.FromArgb(183, 28, 28);
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                }
                else if (estatus == "Mostrador")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(0, 229, 255);
                    e.CellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                }
            }
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            VolverALogin = true;
            this.Close();
        }
    }
}