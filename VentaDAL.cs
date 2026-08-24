using System.Data;
using System.Data.SqlClient;
using System.Xml;
using TiendaVentas.Models;
using System.Collections.Generic;
using System;

namespace TiendaVentas.Data
{
    /// <summary>
    /// Capa de Acceso a Datos para Ventas
    /// DEMOSTRACION ADO.NET: Uso de transacciones SQL, SqlParameter, SqlDataReader
    /// </summary>
    public class VentaDAL
    {
        private readonly Conexion conexion = new Conexion();

        /// <summary>
        /// Registra una nueva venta con su detalle
        /// DEMOSTRACION: TransacciÃ³n SQL para garantizar integridad de datos
        /// La transacciÃ³n asegura que: Venta + DetalleVenta + ActualizarStock
        /// se realicen todos o ninguno (ACID)
        /// </summary>
        public int RegistrarVenta(Venta venta, List<DetalleVenta> detalles)
        {
            int idVenta = 0;
            
            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    
                    // SqlTransaction: Garantiza que todas las operaciones se completen
                    // o ninguna se realice (principio ACID de bases de datos)
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Insertar la venta
                            using (SqlCommand cmdVenta = new SqlCommand(
                                "INSERT INTO Ventas (IdCliente, IdUsuario, Fecha, Total) VALUES (@IdCliente, @IdUsuario, GETDATE(), @Total); SELECT SCOPE_IDENTITY();", 
                                conn, transaction))
                            {
                                // SqlParameter para todos los valores
                                cmdVenta.Parameters.AddWithValue("@IdCliente", venta.IdCliente);
                                cmdVenta.Parameters.AddWithValue("@IdUsuario", venta.IdUsuario);
                                cmdVenta.Parameters.AddWithValue("@Total", venta.Total);
                                
                                // Obtener el ID de la venta insertada
                                idVenta = Convert.ToInt32(cmdVenta.ExecuteScalar());
                            }
                            
                            // 2. Insertar el detalle de venta
                            foreach (var detalle in detalles)
                            {
                                using (SqlCommand cmdDetalle = new SqlCommand(
                                    "INSERT INTO DetalleVenta (IdVenta, IdProducto, Cantidad, PrecioUnitario, Subtotal) VALUES (@IdVenta, @IdProducto, @Cantidad, @PrecioUnitario, @Subtotal)", 
                                    conn, transaction))
                                {
                                    cmdDetalle.Parameters.AddWithValue("@IdVenta", idVenta);
                                    cmdDetalle.Parameters.AddWithValue("@IdProducto", detalle.IdProducto);
                                    cmdDetalle.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                                    cmdDetalle.Parameters.AddWithValue("@PrecioUnitario", detalle.PrecioUnitario);
                                    cmdDetalle.Parameters.AddWithValue("@Subtotal", detalle.Subtotal);
                                    
                                    cmdDetalle.ExecuteNonQuery();
                                }
                                
                                // 3. Actualizar stock del producto
                                using (SqlCommand cmdStock = new SqlCommand(
                                    "UPDATE Productos SET Stock = Stock - @Cantidad WHERE IdProducto = @IdProducto", 
                                    conn, transaction))
                                {
                                    cmdStock.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                                    cmdStock.Parameters.AddWithValue("@IdProducto", detalle.IdProducto);
                                    
                                    cmdStock.ExecuteNonQuery();
                                }
                            }
                            
                            // Confirmar la transacciÃ³n
                            transaction.Commit();
                        }
                        catch
                        {
                            // Si algo falla, revertir todos los cambios
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar venta: " + ex.Message);
            }
            
            return idVenta;
        }

        /// <summary>
        /// Obtiene el detalle de una venta
        /// DEMOSTRACION: SqlDataAdapter + DataTable
        /// </summary>
        public DataTable ObtenerDetalleVenta(int idVenta)
        {
            DataTable tabla = new DataTable();
            
            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ObtenerDetalleVenta", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdVenta", idVenta);
                        
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(tabla);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener detalle de venta: " + ex.Message);
            }
            
            return tabla;
        }

        /// <summary>
        /// Lista todas las ventas
        /// </summary>
        public DataTable ListarVentas()
        {
            DataTable tabla = new DataTable();
            
            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ListarVentas", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(tabla);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar ventas: " + ex.Message);
            }
            
            return tabla;
        }

        /// <summary>
        /// Obtiene estadÃ¡sticas para el dashboard
        /// DEMOSTRACION: MÃºltiples SqlDataReader para diferentes consultas
        /// </summary>
        public Dictionary<string, object> ObtenerEstadisticas()
        {
            var estadisticas = new Dictionary<string, object>();
            
            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    
                    using (SqlCommand cmd = new SqlCommand("sp_ObtenerEstadisticas", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Primer resultado: TotalProductos
                            if (reader.Read())
                            {
                                estadisticas["TotalProductos"] = reader.GetInt32(0);
                            }
                            
                            // Segundo resultado: ProductosBajoStock
                            if (reader.NextResult() && reader.Read())
                            {
                                estadisticas["ProductosBajoStock"] = reader.GetInt32(0);
                            }
                            
                            // Tercer resultado: TotalClientes
                            if (reader.NextResult() && reader.Read())
                            {
                                estadisticas["TotalClientes"] = reader.GetInt32(0);
                            }
                            
                            // Cuarto resultado: TotalVentas
                            if (reader.NextResult() && reader.Read())
                            {
                                estadisticas["TotalVentas"] = reader.GetInt32(0);
                            }
                            
                            // Quinto resultado: TotalVendido
                            if (reader.NextResult() && reader.Read())
                            {
                                estadisticas["TotalVendido"] = reader.GetDecimal(0);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener estadÃ¡sticas: " + ex.Message);
            }
            
            return estadisticas;
        }
    }
}