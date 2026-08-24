using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using TiendaVentas.Data;
using TiendaVentas.Models;

namespace TiendaVentas.Views
{
    /// <summary>
    /// Vista de Punto de Venta TRADICIONAL (ADMINISTRADOR)
    /// </summary>
    public partial class VentasView : UserControl
    {
        private readonly ProductoDAL productoDAL = new ProductoDAL();
        private readonly ClienteDAL clienteDAL = new ClienteDAL();
        private readonly VentaDAL ventaDAL = new VentaDAL();

        // Vuelve a recibir un Usuario (Admin/Vendedor)
        private readonly Usuario usuarioActual;

        private List<DetalleVenta> carrito = new List<DetalleVenta>();

        public VentasView(Usuario usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;

            // Si tienes un textblock para mostrar quién atiende, se actualiza aquí. 
            // Si te marca error en lblClienteActual, coméntalo poniéndole // al inicio de la línea.
            // lblClienteActual.Text = $"Atendiendo como: {usuarioActual.NombreCompleto}";

            CargarProductos();
            CargarClientes(); // Restauramos la carga de la lista desplegable
        }

        private void CargarProductos()
        {
            try
            {
                DataTable tabla = productoDAL.Listar();
                dgProductos.ItemsSource = tabla.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CargarClientes()
        {
            try
            {
                DataTable tabla = clienteDAL.Listar();
                cmbClientes.ItemsSource = tabla.DefaultView;
                cmbClientes.DisplayMemberPath = "Nombres";
                cmbClientes.SelectedValuePath = "IdCliente";
            }
            catch (Exception ex)
            {
                // Si te marca error en "cmbClientes", es porque lo borraste de tu diseño XAML. 
                // Tendrás que volver a agregarlo en tu archivo VentasView.xaml
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBuscarProducto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string busqueda = txtBuscarProducto.Text.Trim();
                DataTable tabla = productoDAL.Buscar(busqueda);
                dgProductos.ItemsSource = tabla.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void txtBuscarProducto_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                string busqueda = txtBuscarProducto.Text.Trim();
                if (!string.IsNullOrEmpty(busqueda))
                {
                    DataTable tabla = productoDAL.Buscar(busqueda);
                    dgProductos.ItemsSource = tabla.DefaultView;
                }
                else
                {
                    CargarProductos();
                }
            }
            catch { }
        }

        private void dgProductos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgProductos.SelectedItem is DataRowView row)
            {
                lblProductoSeleccionado.Text = "Producto: " + row["Nombre"];
                lblPrecioStock.Text = $"Precio: S/ {row["Precio"]} | Stock: {row["Stock"]}";
            }
        }

        private void btnAgregar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgProductos.SelectedItem is not DataRowView row)
                {
                    MessageBox.Show("Seleccione un producto", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int cantidad = int.Parse(txtCantidad.Text);
                int stock = Convert.ToInt32(row["Stock"]);

                if (cantidad > stock)
                {
                    MessageBox.Show($"Stock insuficiente. Máximo: {stock}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cantidad <= 0)
                {
                    MessageBox.Show("La cantidad debe ser mayor a 0", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var detalle = new DetalleVenta
                {
                    IdProducto = Convert.ToInt32(row["IdProducto"]),
                    Producto = row["Nombre"].ToString(),
                    Cantidad = cantidad,
                    PrecioUnitario = Convert.ToDecimal(row["Precio"]),
                    Subtotal = cantidad * Convert.ToDecimal(row["Precio"])
                };

                carrito.Add(detalle);
                dgCarrito.ItemsSource = null;
                dgCarrito.ItemsSource = carrito;

                CalcularTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CalcularTotal()
        {
            decimal total = carrito.Sum(d => d.Subtotal);
            lblTotal.Text = "S/ " + total.ToString("N2");
        }

        private void btnVender_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (carrito.Count == 0)
                {
                    MessageBox.Show("El carrito está vacío. Agregue productos antes de pagar.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Restauramos la validación del ComboBox para elegir a quién venderle
                if (cmbClientes.SelectedItem is not DataRowView clienteRow)
                {
                    MessageBox.Show("Seleccione un cliente para registrar la venta", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                decimal total = carrito.Sum(d => d.Subtotal);

                var venta = new Venta
                {
                    IdCliente = Convert.ToInt32(clienteRow["IdCliente"]),
                    IdUsuario = usuarioActual.IdUsuario,
                    Total = total
                };

                int idVenta = ventaDAL.RegistrarVenta(venta, carrito);

                MessageBox.Show($"Venta registrada exitosamente\nID Venta: {idVenta}", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                carrito.Clear();
                dgCarrito.ItemsSource = null;
                CargarProductos();
                CalcularTotal();
                txtCantidad.Text = "1";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar venta: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}