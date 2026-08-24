using System;
using System.Data;
using System.Data.SqlClient;
using TiendaVentas.Models;

namespace TiendaVentas.Data
{
    /// <summary>
    /// Capa de Acceso a Datos para Clientes
    /// DEMOSTRACION ADO.NET: Uso de SqlConnection, SqlCommand, SqlParameter,
    /// SqlDataAdapter, DataSet, DataTable y SqlDataReader
    /// MODIFICADO: Se agrega método Validar para login de autoservicio
    /// </summary>
    public class ClienteDAL
    {
        private readonly Conexion conexion = new Conexion();

        /// <summary>
        /// Lista todos los clientes
        /// DEMOSTRACION: SqlDataAdapter + DataTable para DataGrid
        /// </summary>
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();

            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ListarClientes", conn))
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
                throw new Exception("Error al listar clientes: " + ex.Message);
            }

            return tabla;
        }

        /// <summary>
        /// Busca clientes por DNI
        /// DEMOSTRACION: SqlParameter para evitar SQL Injection
        /// </summary>
        public DataTable BuscarPorDNI(string dni)
        {
            DataTable tabla = new DataTable();

            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_BuscarClientePorDNI", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // SqlParameter: Previene SQL Injection
                        cmd.Parameters.AddWithValue("@DNI", dni);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(tabla);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar cliente: " + ex.Message);
            }

            return tabla;
        }

        /// <summary>
        /// Obtiene un cliente por su ID
        /// DEMOSTRACION: SqlDataReader para lectura de un solo registro
        /// </summary>
        public Cliente? ObtenerPorId(int idCliente)
        {
            Cliente? cliente = null;

            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT IdCliente, DNI, Nombres, Apellidos, Telefono, Direccion FROM Clientes WHERE IdCliente = @IdCliente", conn))
                    {
                        cmd.CommandType = CommandType.Text;

                        // SqlParameter para el ID
                        cmd.Parameters.AddWithValue("@IdCliente", idCliente);

                        conn.Open();

                        // SqlDataReader: Más eficiente para un solo registro
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cliente = new Cliente
                                {
                                    IdCliente = reader.GetInt32(0),
                                    DNI = reader.GetString(1),
                                    Nombres = reader.GetString(2),
                                    Apellidos = reader.GetString(3),
                                    Telefono = reader.IsDBNull(4) ? null : reader.GetString(4),
                                    Direccion = reader.IsDBNull(5) ? null : reader.GetString(5)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener cliente: " + ex.Message);
            }

            return cliente;
        }

        /// <summary>
        /// Inserta un nuevo cliente
        /// DEMOSTRACION: SqlParameter para todos los valores
        /// </summary>
        public void Insertar(Cliente cliente)
        {
            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_InsertarCliente", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // SqlParameter: Todos los valores parametrizados
                        cmd.Parameters.AddWithValue("@DNI", cliente.DNI);
                        cmd.Parameters.AddWithValue("@Nombres", cliente.Nombres);
                        cmd.Parameters.AddWithValue("@Apellidos", cliente.Apellidos);
                        cmd.Parameters.AddWithValue("@Telefono",
                            cliente.Telefono ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Direccion",
                            cliente.Direccion ?? (object)DBNull.Value);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar cliente: " + ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un cliente existente
        /// </summary>
        public void Actualizar(Cliente cliente)
        {
            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ActualizarCliente", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);
                        cmd.Parameters.AddWithValue("@DNI", cliente.DNI);
                        cmd.Parameters.AddWithValue("@Nombres", cliente.Nombres);
                        cmd.Parameters.AddWithValue("@Apellidos", cliente.Apellidos);
                        cmd.Parameters.AddWithValue("@Telefono",
                            cliente.Telefono ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Direccion",
                            cliente.Direccion ?? (object)DBNull.Value);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar cliente: " + ex.Message);
            }
        }

        /// <summary>
        /// VALIDA LAS CREDENCIALES DE UN CLIENTE (LOGIN DE AUTOSERVICIO)
        /// DEMOSTRACION: SqlDataReader para validación segura
        /// </summary>
        public Cliente? Validar(string dni, string clave)
        {
            Cliente? clienteValido = null;

            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ValidarCliente", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // SqlParameter: EVITA SQL INJECTION en el login
                        cmd.Parameters.AddWithValue("@DNI", dni);
                        cmd.Parameters.AddWithValue("@Clave", clave);

                        conn.Open();

                        // SqlDataReader: Perfecto para validar login de cliente
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                clienteValido = new Cliente
                                {
                                    IdCliente = reader.GetInt32(0),
                                    DNI = reader.GetString(1),
                                    Nombres = reader.GetString(2),
                                    Apellidos = reader.GetString(3),
                                    Telefono = reader.IsDBNull(4) ? null : reader.GetString(4),
                                    Direccion = reader.IsDBNull(5) ? null : reader.GetString(5)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al validar cliente: " + ex.Message);
            }

            return clienteValido;
        }
    }
}