using System.Configuration;
using System.Data.SqlClient;

namespace HYDRA.Datos
{
    public class Conexion
    {
        private readonly string _cadenaConexion;

        public Conexion()
        {
            _cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionHYDRA"].ConnectionString;
        }

        public SqlConnection CrearConexion()
        {
            return new SqlConnection(_cadenaConexion);
        }
    }
}