using El_Tornillo_Feliz.Helpers;
using El_Tornillo_Feliz.Models;

namespace El_Tornillo_Feliz.Forms
{
    public partial class Productos : Form
    {
        public Productos()
        {
            InitializeComponent();
            CargarProductos();
        }

        private void CargarProductos()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = DataStore.Productos;
            dgvProductos.Columns["Id"].HeaderText = "ID";
            dgvProductos.Columns["Nombre"].HeaderText = "Nombre";
            dgvProductos.Columns["Precio"].HeaderText = "Precio ($)";
            dgvProductos.Columns["Stock"].HeaderText = "Stock";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var form = new ProductoForm();
            if (form.ShowDialog() == DialogResult.OK)
                CargarProductos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un producto para editar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var producto = (Producto)dgvProductos.SelectedRows[0].DataBoundItem;
            var form = new ProductoForm(producto);
            if (form.ShowDialog() == DialogResult.OK)
                CargarProductos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un producto para eliminar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacion = MessageBox.Show("¿Estás seguro de eliminar este producto?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                var producto = (Producto)dgvProductos.SelectedRows[0].DataBoundItem;
                DataStore.Productos.Remove(producto);
                CargarProductos();
            }
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Productos_Load(object sender, EventArgs e)
        {

        }
    }
}