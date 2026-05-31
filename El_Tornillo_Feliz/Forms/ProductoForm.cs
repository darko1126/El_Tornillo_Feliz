using El_Tornillo_Feliz.Helpers;
using El_Tornillo_Feliz.Models;

namespace El_Tornillo_Feliz.Forms
{
    public class ProductoForm : Form
    {
        private TextBox txtNombre;
        private TextBox txtPrecio;
        private TextBox txtStock;
        private Button btnGuardar;
        private Button btnCancelar;
        private Producto _producto;

        public ProductoForm(Producto producto = null)
        {
            _producto = producto;
            InitializeComponents();

            if (_producto != null)
            {
                this.Text = "Editar Producto";
                txtNombre.Text = _producto.Nombre;
                txtPrecio.Text = _producto.Precio.ToString();
                txtStock.Text = _producto.Stock.ToString();
            }
            else
            {
                this.Text = "Agregar Producto";
            }
        }

        private void InitializeComponents()
        {
            this.Size = new Size(350, 280);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lblNombre = new Label { Text = "Nombre", Location = new Point(20, 20), AutoSize = true };
            txtNombre = new TextBox { Location = new Point(20, 40), Size = new Size(290, 25) };

            var lblPrecio = new Label { Text = "Precio", Location = new Point(20, 80), AutoSize = true };
            txtPrecio = new TextBox { Location = new Point(20, 100), Size = new Size(290, 25) };

            var lblStock = new Label { Text = "Stock", Location = new Point(20, 140), AutoSize = true };
            txtStock = new TextBox { Location = new Point(20, 160), Size = new Size(290, 25) };

            btnGuardar = new Button
            {
                Text = "Guardar",
                Location = new Point(20, 200),
                Size = new Size(130, 36),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(180, 200),
                Size = new Size(130, 36),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            btnCancelar.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[] {
                lblNombre, txtNombre,
                lblPrecio, txtPrecio,
                lblStock, txtStock,
                btnGuardar, btnCancelar
            });
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            if (!double.TryParse(txtPrecio.Text, out double precio) ||
                !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Precio y Stock deben ser números válidos.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            if (_producto == null)
            {
                DataStore.Productos.Add(new Producto
                {
                    Id = DataStore.NextProductoId,
                    Nombre = txtNombre.Text,
                    Precio = precio,
                    Stock = stock
                });
            }
            else
            {
                _producto.Nombre = txtNombre.Text;
                _producto.Precio = precio;
                _producto.Stock = stock;
            }
        }
    }
}