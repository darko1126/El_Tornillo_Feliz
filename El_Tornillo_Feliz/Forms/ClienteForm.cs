using El_Tornillo_Feliz.Helpers;
using El_Tornillo_Feliz.Models;

namespace El_Tornillo_Feliz.Forms
{
    public class ClienteForm : Form
    {
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private Button btnGuardar;
        private Button btnCancelar;
        private Cliente _cliente;

        public ClienteForm(Cliente cliente = null)
        {
            _cliente = cliente;
            InitializeComponents();

            if (_cliente != null)
            {
                this.Text = "Editar Cliente";
                txtNombre.Text = _cliente.Nombre;
                txtTelefono.Text = _cliente.Telefono;
            }
            else
            {
                this.Text = "Agregar Cliente";
            }
        }

        private void InitializeComponents()
        {
            this.Size = new Size(350, 220);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lblNombre = new Label { Text = "Nombre", Location = new Point(20, 20), AutoSize = true };
            txtNombre = new TextBox { Location = new Point(20, 40), Size = new Size(290, 25) };

            var lblTelefono = new Label { Text = "Teléfono", Location = new Point(20, 80), AutoSize = true };
            txtTelefono = new TextBox { Location = new Point(20, 100), Size = new Size(290, 25) };

            btnGuardar = new Button
            {
                Text = "Guardar",
                Location = new Point(20, 145),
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
                Location = new Point(180, 145),
                Size = new Size(130, 36),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            btnCancelar.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[] {
                lblNombre, txtNombre,
                lblTelefono, txtTelefono,
                btnGuardar, btnCancelar
            });
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            if (_cliente == null)
            {
                DataStore.Clientes.Add(new Cliente
                {
                    Id = DataStore.NextClienteId,
                    Nombre = txtNombre.Text,
                    Telefono = txtTelefono.Text
                });
            }
            else
            {
                _cliente.Nombre = txtNombre.Text;
                _cliente.Telefono = txtTelefono.Text;
            }
        }
    }
}