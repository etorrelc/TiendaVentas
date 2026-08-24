using System;
using System.Data;
using System.Data.SqlClient;

namespace TiendaVentas.Data
{
    /// <summary>
    /// Capa de Acceso a Datos para Categorías
    /// DEMOSTRACION: Uso básico de SqlDataAdapter + DataTable
    /// </summary>
    public class CategoriaDAL
    {
        private readonly Conexion conexion = new Conexion();

        public DataTable Listar()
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