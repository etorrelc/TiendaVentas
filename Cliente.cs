namespace TiendaVentas.Models
{
    /// <summary>
    /// Modelo de entidad: Cliente
    /// Representa la estructura de la tabla Clientes
    /// </summary>
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string DNI { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        
        // Propiedad calculada para mostrar nombre completo
        public string NombreCompleto => $"{Nombres} {Apellidos}";
    }
}