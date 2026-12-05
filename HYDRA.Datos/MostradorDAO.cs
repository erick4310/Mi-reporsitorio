using System.Data;
using System.Data.SqlClient;

namespace HYDRA.Datos
{
    public class MostradorDAO
    {
        private readonly Conexion _conexion = new Conexion();

        public DataTable ConsultarDisponibilidadProductos(string filtro = "")
        {
            string query = @"
                SELECT 
                    p.id_producto AS [ID],
                    p.nombre_producto AS [Producto],
                    ISNULL(SUM(CASE WHEN c.estatus = 'Mostrador' THEN 1 ELSE 0 END), 0) AS [Cajas Mostrador],
                    ISNULL(SUM(CASE WHEN c.estatus = 'Bodega' THEN 1 ELSE 0 END), 0) AS [Cajas Bodega],
                    ISNULL(SUM(CASE WHEN c.estatus IN ('Bodega', 'Mostrador') THEN c.cantidad_piezas ELSE 0 END), 0) AS [Piezas Disponibles],
                    ISNULL(SUM(CASE WHEN c.estatus = 'Dañado' THEN 1 ELSE 0 END), 0) AS [Cajas Dañadas],
                    CASE 
                        WHEN ISNULL(SUM(CASE WHEN c.estatus IN ('Bodega', 'Mostrador') THEN 1 ELSE 0 END), 0) = 0 THEN 'AGOTADO'
                        WHEN ISNULL(SUM(CASE WHEN c.estatus = 'Bodega' THEN 1 ELSE 0 END), 0) <= p.stock_minimo THEN 'STOCK BAJO'
                        ELSE 'DISPONIBLE'
                    END AS [Disponibilidad]
                FROM PRODUCTO p
                LEFT JOIN CAJA c ON p.id_producto = c.id_producto
                WHERE p.estatus_producto = 'Activo'
                  AND (@filtro = '' OR p.nombre_producto LIKE '%' + @filtro + '%' OR c.id_caja LIKE '%' + @filtro + '%')
                GROUP BY p.id_producto, p.nombre_producto, p.stock_minimo
                ORDER BY p.nombre_producto ASC;";

            using (SqlConnection conn = _conexion.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@filtro", filtro.Trim());
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public DataTable ConsultarUbicacionCajas(string filtro = "", int? idProducto = null)
        {
            string query = @"
                SELECT 
                    c.id_caja AS [Código Caja],
                    p.nombre_producto AS [Producto],
                    c.cantidad_piezas AS [Piezas],
                    c.ubicacion_pasillo AS [Ubicación],
                    c.estatus AS [Estatus]
                FROM CAJA c
                INNER JOIN PRODUCTO p ON c.id_producto = p.id_producto
                WHERE c.estatus <> 'Vendido'
                  AND (@idProducto IS NULL OR c.id_producto = @idProducto)
                  AND (@filtro = '' OR c.id_caja LIKE '%' + @filtro + '%' OR p.nombre_producto LIKE '%' + @filtro + '%' OR c.ubicacion_pasillo LIKE '%' + @filtro + '%')
                ORDER BY 
                    CASE c.estatus 
                        WHEN 'Mostrador' THEN 1 
                        WHEN 'Bodega' THEN 2 
                        ELSE 3 
                    END, 
                    c.id_caja ASC;";

            using (SqlConnection conn = _conexion.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@filtro", filtro.Trim());
                cmd.Parameters.AddWithValue("@idProducto", idProducto.HasValue ? (object)idProducto.Value : System.DBNull.Value);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
    }
}