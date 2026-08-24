namespace TiendaVentas.Models
{
    /// <summary>
    /// Modelo de entidad: Categoria
    /// Representa la estructura de la tabla Categorias
    /// </summary>
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }
}