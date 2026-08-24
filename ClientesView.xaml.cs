using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using TiendaVentas.Data;

namespace TiendaVentas.Views
{
    /// <summary>
    /// Vista de Gestión de Clientes
    /// DEMOSTRACION: Uso de SqlDataAdapter + DataTable para DataGrid
    /// </summary>
    public partial class ClientesView : UserControl
    {
        private readonly ClienteDAL clienteDAL = new ClienteDAL();

        public ClientesView()
        {
            InitializeComponent();
            CargarClientes();
        }

        private void CargarClientes()
        {
            try
            {
                DataTable tabla = clienteDAL.Listar();
                dgClientes.ItemsSource = tabla.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string dni = txtBuscar.Text.Trim();
                DataTable tabla = clienteDAL.BuscarPorDNI(dni);
                dgClientes.ItemsSource = tabla.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnNuevo_Click(object sender, RoutedEventArgs e)
        {
            var ventana = new ClienteWindow();
            ventana.ShowDialog();
            CargarClientes();
        }
    }
}