using System;
using System.Data.SqlClient;
using System.IO;

namespace HYDRA.Datos
{
    public class SistemaDAO
    {
        private readonly Conexion _conexion = new Conexion();

        public string RealizarRespaldo(string carpetaDestino = @"C:\RespaldosHYDRA")
        {
            if (!Directory.Exists(carpetaDestino))
            {
                Directory.CreateDirectory(carpetaDestino);
            }

            string nombreArchivo = $"DB_HYDRA_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            string rutaCompleta = Path.Combine(carpetaDestino, nombreArchivo);

            string query = "BACKUP DATABASE [DB_HYDRA] TO DISK = @ruta WITH FORMAT, INIT, NAME = 'Respaldo Completo HYDRA';";

            using (SqlConnection conn = _conexion.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ruta", rutaCompleta);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return rutaCompleta;
        }
    }
}