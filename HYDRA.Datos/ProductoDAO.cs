using System;
using System.Data;
using System.Data.SqlClient;
using HYDRA.Entidades;

namespace HYDRA.Datos
{
    public class ProductoDAO
    {
        private readonly Conexion _conexion = new Conexion();

        public DataTable ListarProductosCatalogo(string filtro = "")
        {
            string query = @"
                SELECT 
                    p.id_producto AS [ID],
                    p.nombre_producto AS [Producto],
                    p.categoria AS [Categoría],
                    ISNULL(p.descripcion, '') AS [Descripción],
                    p.precio_costo AS [Precio Costo],
                    p.stock_minimo AS [Stock Mínimo],
                    ISNULL((SELECT COUNT(*) FROM CAJA c WHERE c.id_producto = p.id_producto AND c.estatus = 'Bodega'), 0) AS [Cajas en Bodega],
                    p.estatus_producto AS [Estatus]
                FROM PRODUCTO p
                WHERE (@filtro = '' 
                       OR p.nombre_producto LIKE '%' + @filtro + '%' 
                       OR p.categoria LIKE '%' + @filtro + '%'
                       OR ISNULL(p.descripcion, '') LIKE '%' + @filtro + '%')
                ORDER BY 
                    CASE WHEN p.estatus_producto = 'Activo' THEN 0 ELSE 1 END,
                    p.nombre_producto ASC;";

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

        public void GuardarProducto(Producto producto)
        {
            using (SqlConnection conn = _conexion.CrearConexion())
            {
                conn.Open();

                string sqlDuplicado = @"SELECT COUNT(*) 
                                        FROM PRODUCTO 
                                        WHERE LOWER(LTRIM(RTRIM(nombre_producto))) = LOWER(@nombre)
                                          AND id_producto <> @id;";
                using (SqlCommand cmdDup = new SqlCommand(sqlDuplicado, conn))
                {
                    cmdDup.Parameters.AddWithValue("@nombre", producto.NombreProducto.Trim());
                    cmdDup.Parameters.AddWithValue("@id", producto.IdProducto);

                    if (Convert.ToInt32(cmdDup.ExecuteScalar()) > 0)
                        throw new InvalidOperationException($"Ya existe un producto registrado como '{producto.NombreProducto.Trim()}'.");
                }

                object valorDescripcion = string.IsNullOrWhiteSpace(producto.Descripcion)
                    ? (object)DBNull.Value
                    : producto.Descripcion.Trim();

                if (producto.IdProducto == 0)
                {
                    string sqlInsert = @"INSERT INTO PRODUCTO (nombre_producto, categoria, stock_minimo, precio_costo, descripcion, estatus_producto)
                                         VALUES (@nombre, @categoria, @stockMinimo, @precioCosto, @descripcion, @estatus);";
                    using (SqlCommand cmdIns = new SqlCommand(sqlInsert, conn))
                    {
                        cmdIns.Parameters.AddWithValue("@nombre", producto.NombreProducto.Trim());
                        cmdIns.Parameters.AddWithValue("@categoria", producto.Categoria.Trim());
                        cmdIns.Parameters.AddWithValue("@stockMinimo", producto.StockMinimo);
                        cmdIns.Parameters.AddWithValue("@precioCosto", producto.PrecioCosto);
                        cmdIns.Parameters.AddWithValue("@descripcion", valorDescripcion);
                        cmdIns.Parameters.AddWithValue("@estatus", producto.EstatusProducto);
                        cmdIns.ExecuteNonQuery();
                    }
                }
                else
                {
                    if (producto.EstatusProducto == "Inactivo")
                    {
                        string sqlCajasActivas = @"SELECT COUNT(*) 
                                                   FROM CAJA 
                                                   WHERE id_producto = @id 
                                                     AND estatus IN ('Bodega', 'Mostrador');";
                        using (SqlCommand cmdAct = new SqlCommand(sqlCajasActivas, conn))
                        {
                            cmdAct.Parameters.AddWithValue("@id", producto.IdProducto);
                            int cajasActivas = Convert.ToInt32(cmdAct.ExecuteScalar());
                            if (cajasActivas > 0)
                                throw new InvalidOperationException($"No se puede desactivar: aún hay {cajasActivas} caja(s) activa(s) en Bodega o Mostrador.");
                        }
                    }

                    string sqlUpdate = @"UPDATE PRODUCTO 
                                         SET nombre_producto = @nombre,
                                             categoria = @categoria,
                                             stock_minimo = @stockMinimo,
                                             precio_costo = @precioCosto,
                                             descripcion = @descripcion,
                                             estatus_producto = @estatus
                                         WHERE id_producto = @id;";
                    using (SqlCommand cmdUpd = new SqlCommand(sqlUpdate, conn))
                    {
                        cmdUpd.Parameters.AddWithValue("@nombre", producto.NombreProducto.Trim());
                        cmdUpd.Parameters.AddWithValue("@categoria", producto.Categoria.Trim());
                        cmdUpd.Parameters.AddWithValue("@stockMinimo", producto.StockMinimo);
                        cmdUpd.Parameters.AddWithValue("@precioCosto", producto.PrecioCosto);
                        cmdUpd.Parameters.AddWithValue("@descripcion", valorDescripcion);
                        cmdUpd.Parameters.AddWithValue("@estatus", producto.EstatusProducto);
                        cmdUpd.Parameters.AddWithValue("@id", producto.IdProducto);
                        cmdUpd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}