using System;
using System.Windows.Forms;
using HYDRA.Datos;
using HYDRA.Entidades;

namespace HYDRA.Presentacion
{
    public partial class FormPanelBodega : Form
    {
        private readonly Usuario _usuarioActual;
        private readonly SistemaDAO _sistemaDao = new SistemaDAO();
        public bool VolverALogin { get; private set; } = false;

        public FormPanelBodega(Usuario usuario)
        {
            InitializeComponent();
            _usuarioActual = usuario;
            lblUsuarioActivo.Text = $"Operador: {_usuarioActual.NombreUsuario}  |  Rol: {_usuarioActual.Rol}";
        }

        public void CargarModulo(UserControl modulo)
        {
            pnlContenedorModulos.Controls.Clear();
            modulo.Dock = DockStyle.Fill;
            pnlContenedorModulos.Controls.Add(modulo);
        }

        private void btnRespaldoBD_Click(object sender, EventArgs e)
        {
            try
            {
                btnRespaldoBD.Enabled = false;
                string rutaBackup = _sistemaDao.RealizarRespaldo();
                MessageBox.Show($"Respaldo completado exitosamente en:\n{rutaBackup}",
                                "RF-09 Respaldo de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al respaldar la base de datos:\n" + ex.Message,
                                "Error de Respaldo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRespaldoBD.Enabled = true;
            }
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            VolverALogin = true;
            this.Close();
        }

        private void btnNavEntrada_Click(object sender, EventArgs e)
        {
            CargarModulo(new UcEntradaBodega(_usuarioActual));
        }

        private void btnNavSalida_Click(object sender, EventArgs e)
        {
            CargarModulo(new UcSalidaBodega(_usuarioActual));
        }

        private void btnNavMerma_Click(object sender, EventArgs e)
        {
            CargarModulo(new UcReporteMerma(_usuarioActual));
        }

        private void btnNavProductos_Click(object sender, EventArgs e)
        {
            CargarModulo(new UcCatalogoProductos(_usuarioActual));
        }
    }
}