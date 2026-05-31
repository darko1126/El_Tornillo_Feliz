using El_Tornillo_Feliz.Helpers;
using El_Tornillo_Feliz.Models;

namespace El_Tornillo_Feliz.Forms
{
    public partial class Ventas : Form
    {
        private List<VentaItem> _carrito = new();
        private double _total = 0;

        public Ventas()
        {
            InitializeComponent();
            CargarClientes();
            CargarProductos();
        }

        private void CargarClientes()
        {
            cmbClientes.DataSource = null;
            cmbClientes.DataSource = DataStore.Clientes;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Id";
        }

        private void CargarProductos()
        {
            cmbProductos.DataSource = null;
            cmbProductos.DataSource = DataStore.Productos;
            cmbProductos.DisplayMember = "Nombre";
            cmbProductos.ValueMember = "Id";
        }

        private void ActualizarCarrito()
        {
            dgvCarrito.DataSource = null;
            dgvCarrito.DataSource = _carrito;
            dgvCarrito.Columns["ProductoId"].Visible = false;
            dgvCarrito.Columns["Nombre"].HeaderText = "Producto";
            dgvCarrito.Columns["Cantidad"].HeaderText = "Cantidad";
            dgvCarrito.Columns["Precio"].HeaderText = "Precio";
            dgvCarrito.Columns["Subtotal"].HeaderText = "Subtotal";
            _total = _carrito.Sum(i => i.Subtotal);
            lblTotal.Text = $"Total: ${_total:N0}";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbProductos.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un producto.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingresa una cantidad válida.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var producto = (Producto)cmbProductos.SelectedItem;

            if (cantidad > producto.Stock)
            {
                MessageBox.Show($"Stock insuficiente. Disponible: {producto.Stock}", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var itemExistente = _carrito.FirstOrDefault(i => i.ProductoId == producto.Id);
            if (itemExistente != null)
            {
                itemExistente.Cantidad += cantidad;
                itemExistente.Subtotal = itemExistente.Cantidad * itemExistente.Precio;
            }
            else
            {
                _carrito.Add(new VentaItem
                {
                    ProductoId = producto.Id,
                    Nombre = producto.Nombre,
                    Cantidad = cantidad,
                    Precio = producto.Precio,
                    Subtotal = producto.Precio * cantidad
                });
            }

            txtCantidad.Clear();
            ActualizarCarrito();
        }

        private void btnEliminarItem_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un item para quitar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = (VentaItem)dgvCarrito.SelectedRows[0].DataBoundItem;
            _carrito.Remove(item);
            ActualizarCarrito();
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un cliente.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_carrito.Count == 0)
            {
                MessageBox.Show("El carrito está vacío.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cliente = (Cliente)cmbClientes.SelectedItem;

            // Descontar stock
            foreach (var item in _carrito)
            {
                var producto = DataStore.Productos.First(p => p.Id == item.ProductoId);
                producto.Stock -= item.Cantidad;
            }

            // Registrar venta
            DataStore.Ventas.Add(new Venta
            {
                Id = DataStore.NextVentaId,
                ClienteId = cliente.Id,
                ClienteNombre = cliente.Nombre,
                Items = new List<VentaItem>(_carrito),
                Total = _total,
                Fecha = DateTime.Now
            });

            MessageBox.Show($"Venta registrada exitosamente.\nTotal: ${_total:N0}",
                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Limpiar carrito
            _carrito.Clear();
            ActualizarCarrito();
        }
    }
}