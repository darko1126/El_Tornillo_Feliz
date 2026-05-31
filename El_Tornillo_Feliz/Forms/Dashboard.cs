using El_Tornillo_Feliz.Helpers;

namespace El_Tornillo_Feliz.Forms
{
    public partial class Dashboard : Form
    {
        private Label lblTotalProductos;
        private Label lblTotalClientes;
        private Label lblVentasHoy;
        private Label lblTotalVendido;

        public Dashboard()
        {
            InitializeComponent();
            ConstruirDashboard();
        }

        private void ConstruirDashboard()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);

            var lblTitulo = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                AutoSize = true,
                Location = new Point(30, 30)
            };

            var configs = new[]
            {
                new { Titulo = "Total Productos", Color = Color.FromArgb(37, 99, 235)   },
                new { Titulo = "Total Clientes",  Color = Color.FromArgb(5, 150, 105)   },
                new { Titulo = "Ventas Hoy",      Color = Color.FromArgb(217, 119, 6)   },
                new { Titulo = "Total Vendido",   Color = Color.FromArgb(147, 51, 234)  },
            };

            var valueLabels = new Label[4];
            int x = 30;

            for (int i = 0; i < configs.Length; i++)
            {
                var panel = new Panel
                {
                    Size = new Size(220, 110),
                    Location = new Point(x, 100),
                    BackColor = configs[i].Color
                };

                var lblTit = new Label
                {
                    Text = configs[i].Titulo,
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.FromArgb(220, 220, 220),
                    AutoSize = true,
                    Location = new Point(15, 15)
                };

                valueLabels[i] = new Label
                {
                    Text = "0",
                    Font = new Font("Segoe UI", 22, FontStyle.Bold),
                    ForeColor = Color.White,
                    AutoSize = true,
                    Location = new Point(15, 45)
                };

                panel.Controls.Add(lblTit);
                panel.Controls.Add(valueLabels[i]);
                this.Controls.Add(panel);
                x += 240;
            }

            lblTotalProductos = valueLabels[0];
            lblTotalClientes = valueLabels[1];
            lblVentasHoy = valueLabels[2];
            lblTotalVendido = valueLabels[3];

            this.Controls.Add(lblTitulo);
        }

        public void Actualizar()
        {
            lblTotalProductos.Text = DataStore.Productos.Count.ToString();
            lblTotalClientes.Text = DataStore.Clientes.Count.ToString();
            lblVentasHoy.Text = DataStore.Ventas.Count(v => v.Fecha.Date == DateTime.Today).ToString();
            lblTotalVendido.Text = $"${DataStore.Ventas.Sum(v => v.Total):N0}";
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (this.Visible)
                Actualizar();
        }
    }
}