using System;
using System.Windows.Forms;
using HYDRA.Datos;
using HYDRA.Entidades;

namespace HYDRA.Presentacion
{
    public partial class FormLogin : Form
    {
        private readonly UsuarioDAO _usuarioDao = new UsuarioDAO();

        public FormLogin()
        {
            InitializeComponent();
            this.AcceptButton = btnIniciarSesion;
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            lblMensajeError.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                lblMensajeError.Text = "Ingresa tu usuario y contraseña.";
                return;
            }

            try
            {
                btnIniciarSesion.Enabled = false;
                Usuario usuario = _usuarioDao.ValidarLogin(txtUsuario.Text, txtContrasena.Text);

                if (usuario == null)
                {
                    lblMensajeError.Text = "Usuario o contraseña incorrectos.";
                    txtContrasena.Clear();
                    txtContrasena.Focus();
                    return;
                }

                RedirigirPorRol(usuario);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar con SQL Server:\n" + ex.Message,
                                "Error de Conexión - HYDRA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnIniciarSesion.Enabled = true;
            }
        }

        private void RedirigirPorRol(Usuario usuario)
        {
            switch (usuario.Rol)
            {
                case "Bodeguero (Almacenista)":
                case "Dueña":
                case "Calidad":
                    FormPanelBodega panelBodega = new FormPanelBodega(usuario);
                    panelBodega.FormClosed += (s, args) =>
                    {
                        if (panelBodega.VolverALogin)
                        {
                            txtContrasena.Clear();
                            this.Show();
                            txtUsuario.Focus();
                        }
                        else
                        {
                            this.Close();
                        }
                    };
                    this.Hide();
                    panelBodega.Show();
                    break;

                case "Vendedor":
                    FormConsultaMostrador consultaMostrador = new FormConsultaMostrador(usuario);
                    consultaMostrador.FormClosed += (s, args) =>
                    {
                        if (consultaMostrador.VolverALogin)
                        {
                            txtContrasena.Clear();
                            this.Show();
                            txtUsuario.Focus();
                        }
                        else
                        {
                            this.Close();
                        }
                    };
                    this.Hide();
                    consultaMostrador.Show();
                    break;

                default:
                    lblMensajeError.Text = "Rol no reconocido en el sistema.";
                    break;
            }
        }
    }
}