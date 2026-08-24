using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using TiendaVentas.Data;

namespace TiendaVentas.Views
{
    /// <summary>
    /// Vista de Gestión de Productos
    /// DEMOSTRACION: Uso de SqlDataAdapter + DataTable para DataGrid
    /// </summary>
    public partial class ProductosView : UserControl
    {
        private readonly ProductoDAL productoDAL = new ProductoDAL();

        public ProductosView()
        {
            InitializeComponent();
            CargarProductos();
        }

        /// <summary>
        /// Carga todos los productos en el DataGrid
        /// DEMOSTRACION: SqlDataAdapter llena un DataTable que se muestra en el DataGrid
        /// </summary>
        private void CargarProductos()
        {
            try
            {
                DataTable tabla = productoDAL.Listar();
                dgProductos.ItemsSource = tabla.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Busca productos por nombre o código
        /// DEMOSTRACION: Uso de SqlParameter para evitar SQL Injection
        /// </summary>
        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string busqueda = txtBuscar.Text.Trim();
                DataTable tabla = productoDAL.Buscar(busqueda);
                dgProductos.ItemsSource = tabla.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnNuevo_Click(object sender, RoutedEventArgs e)
        {
            var ventana = new ProductoWindow();
            ventana.ShowDialog();
            CargarProductos();
        }
    }
}