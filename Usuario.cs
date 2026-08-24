namespace TiendaVentas.Models
{
    /// <summary>
    /// Modelo de entidad: Usuario
    /// Representa la estructura de la tabla Usuarios
    /// </summary>
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Usuario1 { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public string? NombreCompleto { get; set; }
        public bool Estado { get; set; }
    }
}