using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TiendaVentas.Data;
using TiendaVentas.Models;

namespace TiendaVentas.Views
{
    /// <summary>
    /// Ventana de TIENDA VIRTUAL (E-commerce) - CORREGIDO
    /// Interfaz estilo Homecenter/Promart para clientes
    /// Muestra productos como tarjetas en cuadrícula responsive
    /// </summary>
    public partial class TiendaWindow : Window
    {
        private readonly ProductoDAL productoDAL = new ProductoDAL();
        private readonly Cliente clienteActual;

        // Carrito de compras en memoria
        private List<DetalleVenta> carrito = new List<DetalleVenta>();

        public TiendaWindow(Cliente cliente)
        {
            InitializeComponent();
            clienteActual = cliente;

            // Saludo personalizado
            lblSaludo.Text = $"Hola, {cliente.Nombres} {cliente.Apellidos}";

            // Cargar productos
            CargarProductos();
        }

        /// <summary>
        /// Carga todos los productos desde la base de datos
        /// CORRECCION: Convierte DataTable a List<Producto> para que el Binding funcione correctamente
        /// </summary>
        private void CargarProductos()
        {
            try
            {
                DataTable tabla = productoDAL.Listar();

                // CONVERTIR DataTable a List<Producto> para que el Binding reconozca las propiedades
                List<Producto> listaProductos = new List<Producto>();

                foreach (DataRow row in tabla.Rows)
                {
                    // Filtrar solo productos activos
                    if (row["Estado"] != DBNull.Value && Convert.ToBoolean(row["Estado"]))
                    {
                        Producto producto = new Producto
                        {
                            IdProducto = Convert.ToInt32(row["IdProducto"]),
                            Codigo = row["Codigo"].ToString(),
                            Nombre = row["Nombre"].ToString(),
                            Descripcion = row["Descripcion"] != DBNull.Value ? row["Descripcion"].ToString() : "",
                            Precio = Convert.ToDecimal(row["Precio"]),
                            Stock = Convert.ToInt32(row["Stock"]),
                            IdCategoria = Convert.ToInt32(row["IdCategoria"]),
                            Categoria = row["Categoria"] != DBNull.Value ? row["Categoria"].ToString() : "",
                            Estado = Convert.ToBoolean(row["Estado"]),
                            // NUEVO: LECTURA DE LA RUTA DE IMAGEN
                            RutaImagen = row.Table.Columns.Contains("RutaImagen") && row["RutaImagen"] != DBNull.Value ? row["RutaImagen"].ToString() : ""
                        };

                        listaProductos.Add(producto);
                    }
                }

                if (listaProductos.Count > 0)
                {
                    icProductos.ItemsSource = listaProductos;
                    // lblSinProductos.Visibility = Visibility.Collapsed;
                }
                else
                {
                    icProductos.ItemsSource = null;
                    // lblSinProductos.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Búsqueda en tiempo real de productos
        /// </summary>
        //private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        //{
        //    try
        //    {
        //        string busqueda = txtBuscar.Text.Trim();

        //        if (!string.IsNullOrEmpty(busqueda))
        //        {
        //            DataTable tabla = productoDAL.Buscar(busqueda);

        //            // También convertir el resultado de búsqueda a List<Producto>
        //            List<Producto> listaProductos = new List<Producto>();

        //            foreach (DataRow row in tabla.Rows)
        //            {
        //                if (row["Estado"] != DBNull.Value && Convert.ToBoolean(row["Estado"]))
        //                {
        //                    Producto producto = new Producto
        //                    {
        // IdProducto = Convert.ToInt32(row["IdProducto"]),
        // Codigo = row["Codigo"].ToString(),
        // Nombre = row["Nombre"].ToString(),
        // Descripcion = row["Descripcion"] != DBNull.Value ? row["Descripcion"].ToString() : "",
        // Precio = Convert.ToDecimal(row["Precio"]),
        // Stock = Convert.ToInt32(row["Stock"]),
        // IdCategoria = Convert.ToInt32(row["IdCategoria"]),
        // Categoria = row["Categoria"] != DBNull.Value ? row["Categoria"].ToString() : "",
        // Estado = Convert.ToBoolean(row["Estado"]),
        // RutaImagen = row.Table.Columns.Contains("RutaImagen") && row["RutaImagen"] != DBNull.Value ? row["RutaImagen"].ToString() : ""
        //                    };

        //                    listaProductos.Add(producto);
        //                }
        //            }

        //            icProductos.ItemsSource = listaProductos;
        //        }
        //        else
        //        {
        //            CargarProductos();
        //        }
        //    }
        //    catch { }
        //}

        /// <summary>
        /// Botón buscar (también funciona con Enter)
        /// </summary>
        //private void btnBuscar_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        string busqueda = txtBuscar.Text.Trim();
        //        DataTable tabla = productoDAL.Buscar(busqueda);

        //        // Convertir a List<Producto>
        //        List<Producto> listaProductos = new List<Producto>();

        //        foreach (DataRow row in tabla.Rows)
        //        {
        //            if (row["Estado"] != DBNull.Value && Convert.ToBoolean(row["Estado"]))
        //            {
        //                Producto producto = new Producto
        //                {
        // IdProducto = Convert.ToInt32(row["IdProducto"]),
        // Codigo = row["Codigo"].ToString(),
        // Nombre = row["Nombre"].ToString(),
        // Descripcion = row["Descripcion"] != DBNull.Value ? row["Descripcion"].ToString() : "",
        // Precio = Convert.ToDecimal(row["Precio"]),
        // Stock = Convert.ToInt32(row["Stock"]),
        // IdCategoria = Convert.ToInt32(row["IdCategoria"]),
        // Categoria = row["Categoria"] != DBNull.Value ? row["Categoria"].ToString() : "",
        // Estado = Convert.ToBoolean(row["Estado"]),
        // RutaImagen = row.Table.Columns.Contains("RutaImagen") && row["RutaImagen"] != DBNull.Value ? row["RutaImagen"].ToString() : ""
        //                };

        //                listaProductos.Add(producto);
        //            }
        //        }

        //        icProductos.ItemsSource = listaProductos;
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error: " + ex.Message, "Error",
        //            MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}

        /// <summary>
        /// Evento: Click en "Agregar al Carrito" de cada tarjeta
        /// DEMOSTRACION: Acceso a datos del DataTemplate mediante DataContext
        /// </summary>
        private void btnAgregarAlCarrito_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Obtener el producto desde el DataContext del botón
                // El botón está dentro del DataTemplate, su DataContext es el objeto Producto
                if (sender is Button button && button.DataContext is Producto producto)
                {
                    // Validar stock
                    if (producto.Stock <= 0)
                    {
                        MessageBox.Show("Producto sin stock disponible", "Sin Stock",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Crear detalle de venta (cantidad = 1 por defecto)
                    var detalle = new DetalleVenta
                    {
                        IdProducto = producto.IdProducto,
                        Producto = producto.Nombre,
                        Cantidad = 1,
                        PrecioUnitario = producto.Precio,
                        Subtotal = producto.Precio
                    };

                    // Agregar al carrito
                    carrito.Add(detalle);

                    // Feedback visual
                    int totalItems = carrito.Sum(d => d.Cantidad);
                    decimal total = carrito.Sum(d => d.Subtotal);

                    MessageBox.Show(
                        $"✅ Producto agregado\n\n" +
                        $"Producto: {detalle.Producto}\n" +
                        $"Precio: S/ {detalle.PrecioUnitario:N2}\n\n" +
                        $"🛒 Carrito: {totalItems} productos\n" +
                        $"Total: S/ {total:N2}",
                        "Agregado al Carrito",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Botón "Ver Carrito" - Muestra resumen de compras
        /// </summary>
        private void btnVerCarrito_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (carrito.Count == 0)
                {
                    MessageBox.Show(
                        "Tu carrito está vacío\n\nAgrega productos para comenzar tu compra",
                        "Carrito Vacío",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                    return;
                }

                // Mostrar resumen del carrito
                int totalItems = carrito.Sum(d => d.Cantidad);
                decimal total = carrito.Sum(d => d.Subtotal);

                string mensaje = "🛒 RESUMEN DEL CARRITO\n\n";
                mensaje += $"Total productos: {totalItems}\n";
                mensaje += $"Total a pagar: S/ {total:N2}\n\n";
                mensaje += "Productos:\n";

                foreach (var item in carrito)
                {
                    mensaje += $"• {item.Producto} x{item.Cantidad} - S/ {item.Subtotal:N2}\n";
                }

                mensaje += "\n¿Desea proceder con el pago?";

                var result = MessageBox.Show(mensaje, "Confirmar Compra",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Registrar venta
                    RegistrarVenta();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Registra la venta en la base de datos
        /// DEMOSTRACION: Uso de transacción SQL (Venta + Detalle + Stock)
        /// </summary>
        private void RegistrarVenta()
        {
            try
            {
                decimal total = carrito.Sum(d => d.Subtotal);

                var venta = new Venta
                {
                    IdCliente = clienteActual.IdCliente,
                    IdUsuario = 1, // Usuario genérico para ventas web
                    Total = total
                };

                VentaDAL ventaDAL = new VentaDAL();
                int idVenta = ventaDAL.RegistrarVenta(venta, carrito);

                // Mensaje de éxito
                MessageBox.Show(
                    $"✅ COMPRA EXITOSA\n\n" +
                    $"ID Venta: {idVenta}\n" +
                    $"Total pagado: S/ {total:N2}\n" +
                    $"Productos: {carrito.Count}\n\n" +
                    $"¡Gracias por tu compra, {clienteActual.Nombres}!",
                    "Compra Registrada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );

                // Limpiar carrito
                carrito.Clear();

                // Recargar productos (actualizar stock visual)
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar compra: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Botón Salir - Cierra sesión del cliente
        /// </summary>
        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "¿Seguro que deseas salir?\n\nSe cerrará tu sesión actual",
                "Confirmar Salida",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                LoginWindow login = new LoginWindow();
                login.Show();
                this.Close();
            }
        }
    }
}