using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using HYDRA.Entidades;

namespace HYDRA.Datos
{
    public class UsuarioDAO
    {
        private readonly Conexion _conexion = new Conexion();

        public Usuario ValidarLogin(string nombreUsuario, string contrasenaPlana)
        {
            Usuario usuarioEncontrado = null;
            string hashCalculado = GenerarSha256(contrasenaPlana);

            string query = @"SELECT id_usuario, nombre_usuario, rol, estatus_usuario 
                             FROM USUARIO 
                             WHERE nombre_usuario = @usuario 
                               AND contrasena_hash = @hash 
                               AND estatus_usuario = 'Activo';";

            using (SqlConnection conn = _conexion.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@usuario", nombreUsuario.Trim());
                cmd.Parameters.AddWithValue("@hash", hashCalculado);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        usuarioEncontrado = new Usuario
                        {
                            IdUsuario = Convert.ToInt32(reader["id_usuario"]),
                            NombreUsuario = reader["nombre_usuario"].ToString(),
                            Rol = reader["rol"].ToString(),
                            EstatusUsuario = reader["estatus_usuario"].ToString()
                        };
                    }
                }
            }

            return usuarioEncontrado;
        }

        private string GenerarSha256(string textoPlano)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(textoPlano));
                StringBuilder sb = new StringBuilder(64);
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("X2"));
                }
                return sb.ToString();
            }
        }
    }
}
