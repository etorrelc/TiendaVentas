using System;
using System.Data;
using System.Data.SqlClient;
using TiendaVentas.Models;

namespace TiendaVentas.Data
{
    /// <summary>
    /// Capa de Acceso a Datos para Productos
    /// ACTUALIZADO: Se agregó soporte para la columna RutaImagen
    /// </summary>
    public class ProductoDAL
    {
        private readonly Conexion conexion = new Conexion();

        /// <summary>
        /// Lista todos los productos activos
        /// </summary>
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();

            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ListarProductos", conn))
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
                throw new Exception("Error al listar productos: " + ex.Message);
            }

            return tabla;
        }

        /// <summary>
        /// Busca productos por nombre o código
        /// </summary>
        public DataTable Buscar(string busqueda)
        {
            DataTable tabla = new DataTable();

            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_BuscarProductos", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Busqueda", busqueda);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(tabla);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar productos: " + ex.Message);
            }

            return tabla;
        }

        /// <summary>
        /// Obtiene un producto por su código
        /// </summary>
        public Producto? ObtenerPorCodigo(string codigo)
        {
            Producto? producto = null;

            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ObtenerProductoPorCodigo", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Codigo", codigo);

                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                producto = new Producto
                                {
                                    IdProducto = reader.GetInt32(0),
                                    Codigo = reader.GetString(1),
                                    Nombre = reader.GetString(2),
                                    Descripcion = reader.IsDBNull(3) ? null : reader.GetString(3),
                                    Precio = reader.GetDecimal(4),
                                    Stock = reader.GetInt32(5),
                                    IdCategoria = reader.GetInt32(6),
                                    Categoria = reader.IsDBNull(7) ? null : reader.GetString(7),
                                    Estado = reader.GetBoolean(8),
                                    // AQUI SE LEE LA IMAGEN (Columna 9)
                                    RutaImagen = reader.IsDBNull(9) ? null : reader.GetString(9)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener producto: " + ex.Message);
            }

            return producto;
        }

        /// <summary>
        /// Obtiene un producto por su ID
        /// </summary>
        public Producto? ObtenerPorId(int id)
        {
            Producto? producto = null;

            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ObtenerProductoPorId", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdProducto", id);

                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                producto = new Producto
                                {
                                    IdProducto = reader.GetInt32(0),
                                    Codigo = reader.GetString(1),
                                    Nombre = reader.GetString(2),
                                    Descripcion = reader.IsDBNull(3) ? null : reader.GetString(3),
                                    Precio = reader.GetDecimal(4),
                                    Stock = reader.GetInt32(5),
                                    IdCategoria = reader.GetInt32(6),
                                    Categoria = reader.IsDBNull(7) ? null : reader.GetString(7),
                                    Estado = reader.GetBoolean(8),
                                    // AQUI SE LEE LA IMAGEN (Columna 9)
                                    RutaImagen = reader.IsDBNull(9) ? null : reader.GetString(9)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener producto por ID: " + ex.Message);
            }

            return producto;
        }

        /// <summary>
        /// Inserta un nuevo producto
        /// </summary>
        public void Insertar(Producto producto)
        {
            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_InsertarProducto", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Codigo", producto.Codigo);
                        cmd.Parameters.AddWithValue("@Nombre", producto.Nombre);
                        cmd.Parameters.AddWithValue("@Descripcion", producto.Descripcion ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Precio", producto.Precio);
                        cmd.Parameters.AddWithValue("@Stock", producto.Stock);
                        cmd.Parameters.AddWithValue("@IdCategoria", producto.IdCategoria);

                        // SE ENVÍA LA IMAGEN A SQL
                        cmd.Parameters.AddWithValue("@RutaImagen", producto.RutaImagen ?? (object)DBNull.Value);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar producto: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un producto existente
        /// </summary>
        public void Actualizar(Producto producto)
        {
            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ActualizarProducto", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@IdProducto", producto.IdProducto);
                        cmd.Parameters.AddWithValue("@Codigo", producto.Codigo);
                        cmd.Parameters.AddWithValue("@Nombre", producto.Nombre);
                        cmd.Parameters.AddWithValue("@Descripcion", producto.Descripcion ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Precio", producto.Precio);
                        cmd.Parameters.AddWithValue("@Stock", producto.Stock);
                        cmd.Parameters.AddWithValue("@IdCategoria", producto.IdCategoria);

                        // SE ENVÍA LA IMAGEN A SQL
                        cmd.Parameters.AddWithValue("@RutaImagen", producto.RutaImagen ?? (object)DBNull.Value);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar producto: " + ex.Message);
            }
        }

        /// <summary>
        /// Desactiva un producto (soft delete)
        /// </summary>
        public void Desactivar(int idProducto)
        {
            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_DesactivarProducto", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdProducto", idProducto);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al desactivar producto: " + ex.Message);
            }
        }

        /// <summary>
        /// Lista todas las categorías
        /// </summary>
        public DataTable ListarCategorias()
        {
            DataTable tabla = new DataTable();

            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ListarCategorias", conn))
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
                throw new Exception("Error al listar categorías: " + ex.Message);
            }

            return tabla;
        }
    }
}