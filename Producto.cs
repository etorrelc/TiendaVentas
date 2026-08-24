namespace TiendaVentas.Models
{
    /// <summary>
    /// Modelo de entidad: Producto
    /// Representa la estructura de la tabla Productos
    /// </summary>
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int IdCategoria { get; set; }
        public string? Categoria { get; set; }
        public bool Estado { get; set; }
        public string RutaImagen { get; set; }
    }
}