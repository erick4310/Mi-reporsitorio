using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HYDRA.Entidades;

namespace HYDRA.Datos
{
    public class CajaDAO
    {
        private readonly Conexion _conexion = new Conexion();

        public List<OpcionCombo> ObtenerProductosActivos()
        {
            var lista = new List<OpcionCombo>();
            string query = "SELECT id_producto, nombre_producto FROM PRODUCTO WHERE estatus_producto = 'Activo' ORDER BY nombre_producto;";

            using (SqlConnection conn = _conexion.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new OpcionCombo
                        {
                            Id = Convert.ToInt32(dr["id_producto"]),
                            Texto = dr["nombre_producto"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public List<OpcionCombo> ObtenerProveedoresActivos()
        {
            var lista = new List<OpcionCombo>();
            string query = "SELECT id_proveedor, nombre_empresa FROM PROVEEDOR WHERE estatus_proveedor = 'Activo' ORDER BY nombre_empresa;";

            using (SqlConnection conn = _conexion.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new OpcionCombo
                        {
                            Id = Convert.ToInt32(dr["id_proveedor"]),
                            Texto = dr["nombre_empresa"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public string SugerirSiguienteCodigoCaja()
        {
            using (SqlConnection conn = _conexion.CrearConexion())
            {
                conn.Open();
                int numero = 1;

                using (SqlCommand cmdCount = new SqlCommand("SELECT COUNT(*) FROM CAJA;", conn))
                {
                    numero = Convert.ToInt32(cmdCount.ExecuteScalar()) + 1;
                }

                while (true)
                {
                    string candidato = $"HYD-BOX-{numero:D3}";
                    using (SqlCommand cmdExiste = new SqlCommand("SELECT COUNT(*) FROM CAJA WHERE id_caja = @id;", conn))
                    {
                        cmdExiste.Parameters.AddWithValue("@id", candidato);
                        if (Convert.ToInt32(cmdExiste.ExecuteScalar()) == 0)
                        {
                            return candidato;
                        }
                    }
                    numero++;
                }
            }
        }

        public string RegistrarEntrada(Caja caja, int idUsuario)
        {
            using (SqlConnection conn = _conexion.CrearConexion())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Validar que el código de caja no esté duplicado (RF-02)
                        string sqlValidar = "SELECT COUNT(*) FROM CAJA WHERE id_caja = @id_caja;";
                        using (SqlCommand cmdVal = new SqlCommand(sqlValidar, conn, tx))
                        {
                            cmdVal.Parameters.AddWithValue("@id_caja", caja.IdCaja.Trim());
                            if (Convert.ToInt32(cmdVal.ExecuteScalar()) > 0)
                            {
                                throw new InvalidOperationException($"El código '{caja.IdCaja}' ya existe en el inventario.");
                            }
                        }

                        // 2. Insertar en CAJA con estatus 'Bodega'
                        string sqlCaja = @"INSERT INTO CAJA (id_caja, id_producto, id_proveedor, cantidad_piezas, ubicacion_pasillo, numero_pedimento, estatus)
                                           VALUES (@id_caja, @id_producto, @id_proveedor, @cantidad, @pasillo, @pedimento, 'Bodega');";
                        using (SqlCommand cmdCaja = new SqlCommand(sqlCaja, conn, tx))
                        {
                            cmdCaja.Parameters.AddWithValue("@id_caja", caja.IdCaja.Trim());
                            cmdCaja.Parameters.AddWithValue("@id_producto", caja.IdProducto);
                            cmdCaja.Parameters.AddWithValue("@id_proveedor", caja.IdProveedor);
                            cmdCaja.Parameters.AddWithValue("@cantidad", caja.CantidadPiezas);
                            cmdCaja.Parameters.AddWithValue("@pasillo", caja.UbicacionPasillo.Trim());
                            cmdCaja.Parameters.AddWithValue("@pedimento",
                                string.IsNullOrWhiteSpace(caja.NumeroPedimento) ? (object)DBNull.Value : caja.NumeroPedimento.Trim());
                            cmdCaja.ExecuteNonQuery();
                        }

                        // 3. Registrar en MOVIMIENTO y obtener el folio generado
                        string sqlMov = @"INSERT INTO MOVIMIENTO (id_caja, id_usuario, tipo_movimiento, observacion)
                                          OUTPUT INSERTED.folio_movimiento
                                          VALUES (@id_caja, @id_usuario, 'Entrada', @obs);";
                        string folioGenerado;
                        using (SqlCommand cmdMov = new SqlCommand(sqlMov, conn, tx))
                        {
                            cmdMov.Parameters.AddWithValue("@id_caja", caja.IdCaja.Trim());
                            cmdMov.Parameters.AddWithValue("@id_usuario", idUsuario);
                            cmdMov.Parameters.AddWithValue("@obs", $"Ingreso en {caja.UbicacionPasillo.Trim()}");
                            folioGenerado = cmdMov.ExecuteScalar().ToString();
                        }

                        tx.Commit();
                        return folioGenerado;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable ListarCajasEnBodega()
        {
            string query = @"SELECT c.id_caja AS [Código Caja],
                                    p.nombre_producto AS [Producto],
                                    c.cantidad_piezas AS [Piezas],
                                    c.ubicacion_pasillo AS [Ubicación],
                                    ISNULL(c.numero_pedimento, 'S/N') AS [Pedimento],
                                    c.estatus AS [Estatus]
                             FROM CAJA c
                             INNER JOIN PRODUCTO p ON c.id_producto = p.id_producto
                             WHERE c.estatus = 'Bodega'
                             ORDER BY c.id_caja DESC;";

            using (SqlConnection conn = _conexion.CrearConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable ListarCajasParaSalida()
        {
            string query = @"SELECT c.id_caja AS [Código Caja],
                                    p.nombre_producto AS [Producto],
                                    c.cantidad_piezas AS [Piezas],
                                    c.ubicacion_pasillo AS [Ubicación],
                                    c.estatus AS [Estatus]
                             FROM CAJA c
                             INNER JOIN PRODUCTO p ON c.id_producto = p.id_producto
                             WHERE c.estatus <> 'Vendido'
                             ORDER BY c.estatus ASC, c.id_caja ASC;";

            using (SqlConnection conn = _conexion.CrearConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public ResultadoSalida RegistrarSalida(string idCaja, string nuevoEstatus, int idUsuario)
        {
            using (SqlConnection conn = _conexion.CrearConexion())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Consultar estado actual de la caja y stock mínimo del producto
                        string sqlConsulta = @"SELECT c.estatus, c.id_producto, p.nombre_producto, p.stock_minimo
                                               FROM CAJA c WITH (UPDLOCK, ROWLOCK)
                                               INNER JOIN PRODUCTO p ON c.id_producto = p.id_producto
                                               WHERE c.id_caja = @id_caja;";

                        string estatusActual;
                        int idProducto;
                        string nombreProducto;
                        int stockMinimo;

                        using (SqlCommand cmdQ = new SqlCommand(sqlConsulta, conn, tx))
                        {
                            cmdQ.Parameters.AddWithValue("@id_caja", idCaja.Trim());
                            using (SqlDataReader dr = cmdQ.ExecuteReader())
                            {
                                if (!dr.Read())
                                    throw new InvalidOperationException($"No se encontraron cajas con el código '{idCaja}'.");

                                estatusActual = dr["estatus"].ToString();
                                idProducto = Convert.ToInt32(dr["id_producto"]);
                                nombreProducto = dr["nombre_producto"].ToString();
                                stockMinimo = Convert.ToInt32(dr["stock_minimo"]);
                            }
                        }

                        // 2. Validar bloqueos por merma o salidas repetidas (CA-05.1)
                        if (estatusActual == "Dañado")
                            throw new InvalidOperationException("Operación Denegada: La caja se encuentra marcada como DAÑADA/BLOQUEADA.");

                        if (estatusActual == "Vendido")
                            throw new InvalidOperationException($"La caja '{idCaja}' ya fue registrada como VENDIDA.");

                        if (estatusActual == nuevoEstatus)
                            throw new InvalidOperationException($"La caja '{idCaja}' ya tiene estatus '{nuevoEstatus}'.");

                        // 3. Actualizar estatus en CAJA
                        string sqlUpdate = "UPDATE CAJA SET estatus = @estatus WHERE id_caja = @id_caja;";
                        using (SqlCommand cmdUpd = new SqlCommand(sqlUpdate, conn, tx))
                        {
                            cmdUpd.Parameters.AddWithValue("@estatus", nuevoEstatus);
                            cmdUpd.Parameters.AddWithValue("@id_caja", idCaja.Trim());
                            cmdUpd.ExecuteNonQuery();
                        }

                        // 4. Registrar movimiento de salida y obtener folio
                        string sqlMov = @"INSERT INTO MOVIMIENTO (id_caja, id_usuario, tipo_movimiento, observacion)
                                          OUTPUT INSERTED.folio_movimiento
                                          VALUES (@id_caja, @id_usuario, 'Salida', @obs);";
                        string folioMovimiento;
                        using (SqlCommand cmdMov = new SqlCommand(sqlMov, conn, tx))
                        {
                            cmdMov.Parameters.AddWithValue("@id_caja", idCaja.Trim());
                            cmdMov.Parameters.AddWithValue("@id_usuario", idUsuario);
                            cmdMov.Parameters.AddWithValue("@obs", $"Salida hacia {nuevoEstatus}");
                            folioMovimiento = cmdMov.ExecuteScalar().ToString();
                        }

                        // 5. Verificar existencias restantes en Bodega (verificarStockMinimo)
                        string sqlStock = "SELECT COUNT(*) FROM CAJA WHERE id_producto = @id_producto AND estatus = 'Bodega';";
                        int cajasRestantes;
                        using (SqlCommand cmdStock = new SqlCommand(sqlStock, conn, tx))
                        {
                            cmdStock.Parameters.AddWithValue("@id_producto", idProducto);
                            cajasRestantes = Convert.ToInt32(cmdStock.ExecuteScalar());
                        }

                        tx.Commit();

                        return new ResultadoSalida
                        {
                            IdCaja = idCaja.Trim(),
                            NombreProducto = nombreProducto,
                            NuevoEstatus = nuevoEstatus,
                            FolioMovimiento = folioMovimiento,
                            CajasRestantesBodega = cajasRestantes,
                            StockMinimo = stockMinimo,
                            StockBajo = (cajasRestantes <= stockMinimo)
                        };
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}