using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using TiendaVentas.Data;

namespace TiendaVentas.Views
{
    /// <summary>
    /// Vista de lista de ventas
    /// DEMOSTRACION: SqlDataAdapter + DataTable para mostrar historial
    /// </summary>
    public partial class ListaVentasView : UserControl
    {
        private readonly VentaDAL ventaDAL = new VentaDAL();

        public ListaVentasView()
        {
            InitializeComponent();
            CargarVentas();
        }

        private void CargarVentas()
        {
            try
            {
                DataTable tabla = ventaDAL.ListarVentas();
                dgVentas.ItemsSource = tabla.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}