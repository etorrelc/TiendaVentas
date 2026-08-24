using System;

namespace TiendaVentas.Models
{
    /// <summary>
    /// Modelo de entidad: Venta
    /// Representa la estructura de la tabla Ventas
    /// </summary>
    public class Venta
    {
        public int IdVenta { get; set; }
        public int IdCliente { get; set; }
        public int IdUsuario { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        
        // Propiedades adicionales para mostrar información
        public string? Cliente { get; set; }
        public string? Vendedor { get; set; }
    }
}