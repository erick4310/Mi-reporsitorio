using System;
using System.Data;
using System.Data.SqlClient;
using HYDRA.Entidades;

namespace HYDRA.Datos
{
    public class MermaDAO
    {
        private readonly Conexion _conexion = new Conexion();

        public DataTable ListarCajasParaInspeccion()
        {
            string query = @"SELECT c.id_caja AS [Código Caja],
                                    p.nombre_producto AS [Producto],
                                    c.cantidad_piezas AS [Piezas],
                                    c.ubicacion_pasillo AS [Ubicación],
                                    c.estatus AS [Estatus]
                             FROM CAJA c
                             INNER JOIN PRODUCTO p ON c.id_producto = p.id_producto
                             WHERE c.estatus <> 'Vendido'
                             ORDER BY CASE WHEN c.estatus = 'Dañado' THEN 1 ELSE 0 END, c.id_caja ASC;";

            using (SqlConnection conn = _conexion.CrearConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public string ReportarCajaDanada(Merma merma)
        {
            using (SqlConnection conn = _conexion.CrearConexion())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Validar existencia y estatus actual de la caja
                        string sqlCheck = "SELECT estatus FROM CAJA WITH (UPDLOCK, ROWLOCK) WHERE id_caja = @id_caja;";
                        string estatusActual;

                        using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn, tx))
                        {
                            cmdCheck.Parameters.AddWithValue("@id_caja", merma.IdCaja.Trim());
                            object result = cmdCheck.ExecuteScalar();

                            if (result == null)
                                throw new InvalidOperationException($"No existe ninguna caja con el código '{merma.IdCaja}'.");

                            estatusActual = result.ToString();
                        }

                        if (estatusActual == "Dañado")
                            throw new InvalidOperationException($"La caja '{merma.IdCaja}' ya fue bloqueada previamente por merma.");

                        if (estatusActual == "Vendido")
                            throw new InvalidOperationException($"No se puede reportar merma sobre '{merma.IdCaja}' porque ya figura como VENDIDA.");

                        // 2. Bloquear caja en inventario físico (bloquearPorMerma)
                        string sqlUpdateCaja = "UPDATE CAJA SET estatus = 'Dañado' WHERE id_caja = @id_caja;";
                        using (SqlCommand cmdUpd = new SqlCommand(sqlUpdateCaja, conn, tx))
                        {
                            cmdUpd.Parameters.AddWithValue("@id_caja", merma.IdCaja.Trim());
                            cmdUpd.ExecuteNonQuery();
                        }

                        // 3. Insertar registro en MERMA
                        string sqlInsertMerma = @"INSERT INTO MERMA (id_caja, motivo_defecto, observacion, id_usuario)
                                                  VALUES (@id_caja, @motivo, @observacion, @id_usuario);";
                        using (SqlCommand cmdMerma = new SqlCommand(sqlInsertMerma, conn, tx))
                        {
                            cmdMerma.Parameters.AddWithValue("@id_caja", merma.IdCaja.Trim());
                            cmdMerma.Parameters.AddWithValue("@motivo", merma.MotivoDefecto.Trim());
                            cmdMerma.Parameters.AddWithValue("@observacion", merma.Observacion.Trim());
                            cmdMerma.Parameters.AddWithValue("@id_usuario", merma.IdUsuario);
                            cmdMerma.ExecuteNonQuery();
                        }

                        // 4. Registrar movimiento de merma y devolver folio
                        string sqlMov = @"INSERT INTO MOVIMIENTO (id_caja, id_usuario, tipo_movimiento, observacion)
                                          OUTPUT INSERTED.folio_movimiento
                                          VALUES (@id_caja, @id_usuario, 'Merma', @obs);";
                        string folioMovimiento;
                        using (SqlCommand cmdMov = new SqlCommand(sqlMov, conn, tx))
                        {
                            cmdMov.Parameters.AddWithValue("@id_caja", merma.IdCaja.Trim());
                            cmdMov.Parameters.AddWithValue("@id_usuario", merma.IdUsuario);
                            cmdMov.Parameters.AddWithValue("@obs", $"Bloqueo por merma: {merma.MotivoDefecto.Trim()}");
                            folioMovimiento = cmdMov.ExecuteScalar().ToString();
                        }

                        tx.Commit();
                        return folioMovimiento;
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