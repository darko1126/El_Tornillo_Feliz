namespace El_Tornillo_Feliz.Forms
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PnelsideBar = new Panel();
            btnReportes = new Button();
            btnVentas = new Button();
            btnClientes = new Button();
            btnProductos = new Button();
            btnDashboard = new Button();
            lblNombreApp = new Label();
            panelContenido = new Panel();
            PnelsideBar.SuspendLayout();
            SuspendLayout();
            // 
            // PnelsideBar
            // 
            PnelsideBar.BackColor = Color.DarkBlue;
            PnelsideBar.Controls.Add(btnReportes);
            PnelsideBar.Controls.Add(btnVentas);
            PnelsideBar.Controls.Add(btnClientes);
            PnelsideBar.Controls.Add(btnProductos);
            PnelsideBar.Controls.Add(btnDashboard);
            PnelsideBar.Controls.Add(lblNombreApp);
            PnelsideBar.Dock = DockStyle.Left;
            PnelsideBar.Location = new Point(0, 0);
            PnelsideBar.Name = "PnelsideBar";
            PnelsideBar.Size = new Size(200, 661);
            PnelsideBar.TabIndex = 0;
            // 
            // btnReportes
            // 
            btnReportes.FlatAppearance.BorderSize = 0;
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.ForeColor = Color.White;
            btnReportes.Location = new Point(12, 298);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(180, 45);
            btnReportes.TabIndex = 5;
            btnReportes.Text = "Reportes";
            btnReportes.TextAlign = ContentAlignment.MiddleLeft;
            btnReportes.UseVisualStyleBackColor = true;
            btnReportes.Click += btnReportes_Click;
            // 
            // btnVentas
            // 
            btnVentas.FlatAppearance.BorderSize = 0;
            btnVentas.FlatStyle = FlatStyle.Flat;
            btnVentas.ForeColor = Color.White;
            btnVentas.Location = new Point(12, 238);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(180, 45);
            btnVentas.TabIndex = 4;
            btnVentas.Text = "Ventas";
            btnVentas.TextAlign = ContentAlignment.MiddleLeft;
            btnVentas.UseVisualStyleBackColor = true;
            btnVentas.Click += btnVentas_Click;
            // 
            // btnClientes
            // 
            btnClientes.FlatAppearance.BorderSize = 0;
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.ForeColor = Color.White;
            btnClientes.Location = new Point(12, 178);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(180, 45);
            btnClientes.TabIndex = 3;
            btnClientes.Text = "Clientes";
            btnClientes.TextAlign = ContentAlignment.MiddleLeft;
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnProductos
            // 
            btnProductos.FlatAppearance.BorderSize = 0;
            btnProductos.FlatStyle = FlatStyle.Flat;
            btnProductos.ForeColor = Color.White;
            btnProductos.Location = new Point(12, 118);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(180, 45);
            btnProductos.TabIndex = 2;
            btnProductos.Text = "Productos";
            btnProductos.TextAlign = ContentAlignment.MiddleLeft;
            btnProductos.UseVisualStyleBackColor = true;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(12, 58);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(180, 45);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // lblNombreApp
            // 
            lblNombreApp.AutoSize = true;
            lblNombreApp.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreApp.ForeColor = Color.White;
            lblNombreApp.Location = new Point(12, 9);
            lblNombreApp.Name = "lblNombreApp";
            lblNombreApp.Padding = new Padding(0, 5, 0, 0);
            lblNombreApp.Size = new Size(115, 25);
            lblNombreApp.TabIndex = 0;
            lblNombreApp.Text = "El Tornillo Feliz";
            // 
            // panelContenido
            // 
            panelContenido.BackColor = Color.White;
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Location = new Point(200, 0);
            panelContenido.Name = "panelContenido";
            panelContenido.Size = new Size(884, 661);
            panelContenido.TabIndex = 1;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 661);
            Controls.Add(panelContenido);
            Controls.Add(PnelsideBar);
            Name = "Main";
            Text = "ElTornilloFeliz";
            WindowState = FormWindowState.Maximized;
            PnelsideBar.ResumeLayout(false);
            PnelsideBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel PnelsideBar;
        private Label lblNombreApp;
        private Button btnReportes;
        private Button btnVentas;
        private Button btnClientes;
        private Button btnProductos;
        private Button btnDashboard;
        private Panel panelContenido;
    }
}