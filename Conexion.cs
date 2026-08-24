using System.Data.SqlClient;

namespace TiendaVentas.Data
{
    /// <summary>
    /// Clase centralizada para la conexión a SQL Server
    /// DEMOSTRACION ADO.NET: Esta clase encapsula la creación de SqlConnection
    /// </summary>
    public class Conexion
    {
        // Cadena de conexión a SQL Server
        // Ajustar "Server=localhost" si el servidor SQL tiene otro nombre
        private readonly string cadenaConexion = 
            "Server=localhost;Database=TiendaVentas;Trusted_Connection=True;TrustServerCertificate=True;";

        /// <summary>
        /// Obtiene una nueva instancia de SqlConnection
        /// DEMOSTRACION: SqlConnection se utiliza para establecer la conexión con SQL Server
        /// </summary>
        /// <returns>Objeto SqlConnection configurado</returns>
        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}