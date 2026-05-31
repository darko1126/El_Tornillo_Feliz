using El_Tornillo_Feliz.Forms;

namespace El_Tornillo_Feliz.Forms
{
    public partial class Main : Form
    {
        private Dashboard _dashboard;
        private Productos _productos;
        private Clientes _clientes;
        private Ventas _ventas;
        private Reportes _reportes;

        public Main()
        {
            InitializeComponent();
            _dashboard = new Dashboard();
            _productos = new Productos();
            _clientes = new Clientes();
            _ventas = new Ventas();
            _reportes = new Reportes();
            MostrarFormulario(_dashboard);
        }

        private void MostrarFormulario(Form form)
        {
            foreach (Control c in panelContenido.Controls)
                c.Hide();

            if (!panelContenido.Controls.Contains(form))
            {
                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;
                panelContenido.Controls.Add(form);
            }

            form.Show();
            form.BringToFront();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            MostrarFormulario(_dashboard);
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            MostrarFormulario(_productos);
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            MostrarFormulario(_clientes);
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            _ventas = new Ventas();
            MostrarFormulario(_ventas);
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            _reportes = new Reportes();
            MostrarFormulario(_reportes);
        }
    }
}