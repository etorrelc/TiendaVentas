using System;
using System.Windows;
using System.Windows.Controls;
using TiendaVentas.Data;

namespace TiendaVentas.Views
{
    /// <summary>
    /// Vista del Dashboard
    /// Muestra estadísticas generales del sistema
    /// DEMOSTRACION: Uso de SqlDataReader para obtener múltiples resultados
    /// </summary>
    public partial class DashboardView : UserControl
    {
        private readonly VentaDAL ventaDAL = new VentaDAL();

        public DashboardView()
        {
            InitializeComponent();
            CargarEstadisticas();
        }

        /// <summary>
        /// Carga las estadísticas desde la base de datos
        /// </summary>
        private void CargarEstadisticas()
        {
            try
            {
                var estadisticas = ventaDAL.ObtenerEstadisticas();

                lblTotalProductos.Text = estadisticas["TotalProductos"].ToString();
                lblBajoStock.Text = estadisticas["ProductosBajoStock"].ToString();
                lblTotalClientes.Text = estadisticas["TotalClientes"].ToString();
                lblTotalVentas.Text = estadisticas["TotalVentas"].ToString();
                lblTotalVendido.Text = "S/ " + ((decimal)estadisticas["TotalVendido"]).ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar estadísticas: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}