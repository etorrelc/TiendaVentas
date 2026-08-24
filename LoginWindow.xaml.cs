using System;
using System.Windows;
using TiendaVentas.Data;
using TiendaVentas.Models;
using TiendaVentas.Views;

namespace TiendaVentas.Views
{
    /// <summary>
    /// Ventana de Login con VALIDACION DUAL
    /// Primero valida contra Usuarios (Admin), luego contra Clientes
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly UsuarioDAL usuarioDAL = new UsuarioDAL();
        private readonly ClienteDAL clienteDAL = new ClienteDAL();

        public LoginWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Evento: Click en botón Ingresar
        /// VALIDACION DUAL:
        /// 1. Intenta validar como Administrador (tabla Usuarios)
        /// 2. Si falla, intenta validar como Cliente (tabla Clientes)
        /// </summary>
        private void btnIngresar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string usuario = txtUsuario.Text.Trim();
                string clave = txtClave.Password.Trim();

                if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
                {
                    lblError.Text = "Ingrese usuario/DNI y contraseña";
                    lblError.Visibility = Visibility.Visible;
                    return;
                }

                // INTENTO 1: Validar como ADMINISTRADOR (tabla Usuarios)
                Usuario? usuarioValido = usuarioDAL.Validar(usuario, clave);

                if (usuarioValido != null)
                {
                    // ÉXITO: Es administrador - Abrir ventana administrativa
                    MainWindow mainWindow = new MainWindow(usuarioValido);
                    mainWindow.Show();
                    this.Close();
                    return;
                }

                // INTENTO 2: Validar como CLIENTE (tabla Clientes)
                // Asumimos que el "usuario" ingresado es el DNI del cliente
                Cliente? clienteValido = clienteDAL.Validar(usuario, clave);

                if (clienteValido != null)
                {
                    // ÉXITO: Es cliente - Abrir tienda virtual
                    TiendaWindow tiendaWindow = new TiendaWindow(clienteValido);
                    tiendaWindow.Show();
                    this.Close();
                    return;
                }

                // Si llegó aquí, las credenciales son inválidas para ambas tablas
                lblError.Text = "Usuario/DNI o contraseña incorrectos";
                lblError.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
                lblError.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Evento: Click en botón cerrar
        /// </summary>
        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}