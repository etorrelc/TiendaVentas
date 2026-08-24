using System;
using System.Windows;
using System.Windows.Controls;
using TiendaVentas.Models;
using TiendaVentas.Views;

namespace TiendaVentas
{
    /// <summary>
    /// Ventana principal ADMINISTRATIVA
    /// Ahora recibe un objeto Usuario (administrador o vendedor)
    /// </summary>
    public partial class MainWindow : Window
    {
        // Cambiamos Cliente por Usuario
        private readonly Usuario usuarioActual;

        // El constructor vuelve a recibir el Usuario
        public MainWindow(Usuario usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;

            // Mostrar nombre del administrador en el menú
            // (Si te marca error en NombreCompleto, cámbialo por usuario.Usuario)
            lblUsuario.Text = usuario.NombreCompleto;
            lblUsuario.ToolTip = $"Administrador activo";

            // Cargar vista del Dashboard por defecto al iniciar sesión
            contentPrincipal.Content = new DashboardView();
        }

        private void btnDashboard_Click(object sender, RoutedEventArgs e)
        {
            contentPrincipal.Content = new DashboardView();
        }

        private void btnProductos_Click(object sender, RoutedEventArgs e)
        {
            contentPrincipal.Content = new ProductosView();
        }

        private void btnClientes_Click(object sender, RoutedEventArgs e)
        {
            // HABILITADO: El administrador sí puede gestionar clientes
            // Asumiendo que tu vista se llama ClientesView (como se veía en tus capturas)
            // Si te marca error aquí, coméntalo temporalmente
            // contentPrincipal.Content = new ClientesView(); 
        }

        private void btnVentas_Click(object sender, RoutedEventArgs e)
        {
            // Abre el punto de venta tradicional pasándole el administrador
            contentPrincipal.Content = new VentasView(usuarioActual);
        }

        private void btnListaVentas_Click(object sender, RoutedEventArgs e)
        {
            contentPrincipal.Content = new ListaVentasView();
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("¿Seguro que desea cerrar sesión?", "Confirmar",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                LoginWindow login = new LoginWindow();
                login.Show();
                this.Close();
            }
        }
    }
}