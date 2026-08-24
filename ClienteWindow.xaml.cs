using System;
using System.Windows;
using TiendaVentas.Data;
using TiendaVentas.Models;

namespace TiendaVentas.Views
{
    /// <summary>
    /// Ventana para registrar/editar clientes
    /// DEMOSTRACION: Uso de SqlParameter para INSERT y UPDATE
    /// </summary>
    public partial class ClienteWindow : Window
    {
        private readonly ClienteDAL clienteDAL = new ClienteDAL();
        private int idCliente = 0;

        public ClienteWindow()
        {
            InitializeComponent();
        }

        public ClienteWindow(int id) : this()
        {
            idCliente = id;
            CargarCliente(id);
            Title = "Editar Cliente";
        }

        private void CargarCliente(int id)
        {
            var cliente = clienteDAL.ObtenerPorId(id);
            if (cliente != null)
            {
                txtDNI.Text = cliente.DNI;
                txtNombres.Text = cliente.Nombres;
                txtApellidos.Text = cliente.Apellidos;
                txtTelefono.Text = cliente.Telefono;
                txtDireccion.Text = cliente.Direccion;
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtDNI.Text) || string.IsNullOrEmpty(txtNombres.Text))
                {
                    MessageBox.Show("Complete DNI y nombres", "Validación",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var cliente = new Cliente
                {
                    IdCliente = idCliente,
                    DNI = txtDNI.Text.Trim(),
                    Nombres = txtNombres.Text.Trim(),
                    Apellidos = txtApellidos.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim()
                };

                if (idCliente == 0)
                {
                    clienteDAL.Insertar(cliente);
                    MessageBox.Show("Cliente registrado", "Éxito",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    clienteDAL.Actualizar(cliente);
                    MessageBox.Show("Cliente actualizado", "Éxito",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}