using System;
using System.Data;
using System.Data.SqlClient;
using TiendaVentas.Models;

namespace TiendaVentas.Data
{
    /// <summary>
    /// Capa de Acceso a Datos para Usuarios
    /// DEMOSTRACION ADO.NET: Uso de SqlDataReader para validaciÃ³n de login
    /// </summary>
    public class UsuarioDAL
    {
        private readonly Conexion conexion = new Conexion();

        /// <summary>
        /// Valida las credenciales de un usuario
        /// DEMOSTRACION: SqlDataReader para lectura secuencial eficiente
        /// Es el mÃ©todo ideal para validar login porque solo necesitamos saber si existe UN registro
        /// </summary>
        public Usuario? Validar(string usuario, string clave)
        {
            Usuario? usuarioValido = null;
            
            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ValidarUsuario", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        
                        // SqlParameter: EVITA SQL INJECTION en el login
                        // Esto es CRÃ¡TICO para seguridad
                        // SIN parÃ¡metros: "WHERE Usuario = '" + usuario + "' AND Clave = '" + clave + "'"
                        // CON parÃ¡metros: WHERE Usuario = @Usuario AND Clave = @Clave
                        cmd.Parameters.AddWithValue("@Usuario", usuario);
                        cmd.Parameters.AddWithValue("@Clave", clave);
                        
                        conn.Open();
                        
                        // SqlDataReader: Perfecto para validar login
                        // Solo necesitamos saber si existe un registro, no cargar todos en memoria
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // Si existe un registro, las credenciales son vÃ¡lidas
                            {
                                usuarioValido = new Usuario
                                {
                                    IdUsuario = reader.GetInt32(0),
                                    Usuario1 = reader.GetString(1),
                                    NombreCompleto = reader.IsDBNull(2) ? null : reader.GetString(2),
                                    Estado = reader.GetBoolean(3)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al validar usuario: " + ex.Message);
            }
            
            return usuarioValido;
        }
    }
}