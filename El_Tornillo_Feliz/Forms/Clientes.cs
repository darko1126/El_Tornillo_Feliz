using El_Tornillo_Feliz.Helpers;
using El_Tornillo_Feliz.Models;

namespace El_Tornillo_Feliz.Forms
{
    public partial class Clientes : Form
    {
        public Clientes()
        {
            InitializeComponent();
            CargarClientes();
        }

        private void CargarClientes()
        {
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = DataStore.Clientes;
            dgvClientes.Columns["Id"].HeaderText = "ID";
            dgvClientes.Columns["Nombre"].HeaderText = "Nombre";
            dgvClientes.Columns["Telefono"].HeaderText = "Teléfono";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var form = new ClienteForm();
            if (form.ShowDialog() == DialogResult.OK)
                CargarClientes();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un cliente para editar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var cliente = (Cliente)dgvClientes.SelectedRows[0].DataBoundItem;
            var form = new ClienteForm(cliente);
            if (form.ShowDialog() == DialogResult.OK)
                CargarClientes();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un cliente para eliminar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirmacion = MessageBox.Show("¿Estás seguro de eliminar este cliente?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmacion == DialogResult.Yes)
            {
                var cliente = (Cliente)dgvClientes.SelectedRows[0].DataBoundItem;
                DataStore.Clientes.Remove(cliente);
                CargarClientes();
            }
        }
    }
}