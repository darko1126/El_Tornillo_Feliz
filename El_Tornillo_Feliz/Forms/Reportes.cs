using El_Tornillo_Feliz.Helpers;
using ScottPlot;

namespace El_Tornillo_Feliz.Forms
{
    public partial class Reportes : Form
    {
        private ScottPlot.WinForms.FormsPlot plotVentas;
        private ScottPlot.WinForms.FormsPlot plotProductos;

        public Reportes()
        {
            InitializeComponent();
            ConstruirGraficos();
            CargarReportes();
        }

        private void ConstruirGraficos()
        {
            // Gráfico de barras - Ventas por día
            plotVentas = new ScottPlot.WinForms.FormsPlot
            {
                Location = new Point(20, 420),
                Size = new Size(550, 220)
            };

            // Gráfico de torta - Productos más vendidos
            plotProductos = new ScottPlot.WinForms.FormsPlot
            {
                Location = new Point(600, 420),
                Size = new Size(550, 220)
            };

            this.Controls.Add(plotVentas);
            this.Controls.Add(plotProductos);
        }

        private void CargarReportes()
        {
            // Historial de ventas
            var historial = DataStore.Ventas.Select(v => new
            {
                v.Id,
                Cliente = v.ClienteNombre,
                Items = v.Items.Count,
                Total = $"${v.Total:N0}",
                Fecha = v.Fecha.ToString("dd/MM/yyyy HH:mm")
            }).ToList();

            dgvVentas.DataSource = null;
            dgvVentas.DataSource = historial;

            if (dgvVentas.Columns.Count > 0)
            {
                dgvVentas.Columns["Id"].HeaderText = "ID";
                dgvVentas.Columns["Cliente"].HeaderText = "Cliente";
                dgvVentas.Columns["Items"].HeaderText = "# Items";
                dgvVentas.Columns["Total"].HeaderText = "Total";
                dgvVentas.Columns["Fecha"].HeaderText = "Fecha";
            }

            // Top productos
            var topProductos = DataStore.Ventas
                .SelectMany(v => v.Items)
                .GroupBy(i => i.Nombre)
                .Select(g => new
                {
                    Producto = g.Key,
                    Cantidad = g.Sum(i => i.Cantidad),
                    Total = $"${g.Sum(i => i.Subtotal):N0}"
                })
                .OrderByDescending(x => x.Cantidad)
                .Take(5)
                .ToList();

            dgvTopProductos.DataSource = null;
            dgvTopProductos.DataSource = topProductos;

            if (dgvTopProductos.Columns.Count > 0)
            {
                dgvTopProductos.Columns["Producto"].HeaderText = "Producto";
                dgvTopProductos.Columns["Cantidad"].HeaderText = "Cantidad vendida";
                dgvTopProductos.Columns["Total"].HeaderText = "Total generado";
            }

            // Gráfico de barras - ventas por día
            plotVentas.Plot.Clear();
            var ventasPorDia = DataStore.Ventas
                .GroupBy(v => v.Fecha.Date)
                .Select(g => new { Dia = g.Key.ToString("dd/MM"), Total = g.Sum(v => v.Total) })
                .OrderBy(x => x.Dia)
                .ToList();

            if (ventasPorDia.Any())
            {
                double[] valores = ventasPorDia.Select(v => v.Total).ToArray();
                string[] etiquetas = ventasPorDia.Select(v => v.Dia).ToArray();
                var barras = plotVentas.Plot.Add.Bars(valores);
                barras.ValueLabelStyle.Bold = true;
                foreach (var barra in barras.Bars)
                {
                    barra.Size = 0.3;  // ← aquí controlas el ancho, entre 0.1 y 0.9
                }
                plotVentas.Plot.Axes.Bottom.SetTicks(
                    Enumerable.Range(0, etiquetas.Length).Select(i => (double)i).ToArray(),
                    etiquetas);
            }

            plotVentas.Plot.Title("Ventas por día");
            plotVentas.Plot.YLabel("Total ($)");
            plotVentas.Refresh();

            // Gráfico de torta - top productos
            plotProductos.Plot.Clear();
            var topParaGrafico = DataStore.Ventas
                .SelectMany(v => v.Items)
                .GroupBy(i => i.Nombre)
                .Select(g => new { Nombre = g.Key, Cantidad = (double)g.Sum(i => i.Cantidad) })
                .OrderByDescending(x => x.Cantidad)
                .Take(5)
                .ToList();

            if (topParaGrafico.Any())
            {
                var slices = topParaGrafico.Select(p =>
                    new ScottPlot.PieSlice
                    {
                        Value = p.Cantidad,
                        Label = p.Nombre,
                        FillColor = ScottPlot.Color.RandomHue()
                    }).ToArray();

                plotProductos.Plot.Add.Pie(slices);
                plotProductos.Plot.ShowLegend();
            }

            plotProductos.Plot.Title("Top productos vendidos");
            plotProductos.Refresh();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarReportes();
        }
    }
}