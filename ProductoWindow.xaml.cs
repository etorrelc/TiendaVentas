using System;
using System.Data;
using System.Windows;
using TiendaVentas.Data;
using TiendaVentas.Models;

namespace TiendaVentas.Views
{
    /// <summary>
    /// Ventana para registrar/editar productos
    /// DEMOSTRACION: Uso de SqlParameter para INSERT y UPDATE
    /// </summary>
    public partial class ProductoWindow : Window
    {
        private readonly ProductoDAL productoDAL = new ProductoDAL();
        private readonly CategoriaDAL categoriaDAL = new CategoriaDAL();
        private int idProducto = 0;

        public ProductoWindow()
        {
            InitializeComponent();
            CargarCategorias();
        }

        public ProductoWindow(int id) : this()
        {
            idProducto = id;
            CargarProducto(id);
            Title = "Editar Producto";
        }

        private void CargarCategorias()
        {
            DataTable tabla = categoriaDAL.Listar();
            cmbCategoria.ItemsSource = tabla.DefaultView;
        }

        private void CargarProducto(int id)
        {
            var producto = productoDAL.ObtenerPorId(id);
            if (producto != null)
            {
                txtCodigo.Text = producto.Codigo;
                txtNombre.Text = producto.Nombre;
                txtDescripcion.Text = producto.Descripcion;
                txtPrecio.Text = producto.Precio.ToString();
                txtStock.Text = producto.Stock.ToString();
                cmbCategoria.SelectedValue = producto.IdCategoria;
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validar campos
                if (string.IsNullOrEmpty(txtCodigo.Text) || string.IsNullOrEmpty(txtNombre.Text))
                {
                    MessageBox.Show("Complete código y nombre", "Validación",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var producto = new Producto
                {
                    IdProducto = idProducto,
                    Codigo = txtCodigo.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    Precio = decimal.Parse(txtPrecio.Text),
                    Stock = int.Parse(txtStock.Text),
                    IdCategoria = ((DataRowView)cmbCategoria.SelectedItem).Row.Field<int>("IdCategoria")
                };

                if (idProducto == 0)
                {
                    productoDAL.Insertar(producto);
                    MessageBox.Show("Producto registrado", "Éxito",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    productoDAL.Actualizar(producto);
                    MessageBox.Show("Producto actualizado", "Éxito",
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