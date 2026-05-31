namespace El_Tornillo_Feliz.Forms
{
    partial class Ventas
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            cmbClientes = new ComboBox();
            label2 = new Label();
            cmbProductos = new ComboBox();
            label3 = new Label();
            txtCantidad = new TextBox();
            btnAgregar = new Button();
            label4 = new Label();
            dgvCarrito = new DataGridView();
            lblTotal = new Label();
            btnEliminarItem = new Button();
            btnFinalizar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 84);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 11;
            label1.Text = "Cliente:";
            // 
            // cmbClientes
            // 
            cmbClientes.FormattingEnabled = true;
            cmbClientes.Location = new Point(12, 102);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.Size = new Size(232, 23);
            cmbClientes.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 154);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 9;
            label2.Text = "Producto:";
            // 
            // cmbProductos
            // 
            cmbProductos.FormattingEnabled = true;
            cmbProductos.Location = new Point(12, 172);
            cmbProductos.Name = "cmbProductos";
            cmbProductos.Size = new Size(232, 23);
            cmbProductos.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 221);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 7;
            label3.Text = "Cantidad:";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(12, 239);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(232, 23);
            txtCantidad.TabIndex = 6;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.DarkBlue;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(106, 288);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(138, 27);
            btnAgregar.TabIndex = 5;
            btnAgregar.Text = "Agregar al carrito";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(547, 84);
            label4.Name = "label4";
            label4.Size = new Size(46, 15);
            label4.TabIndex = 4;
            label4.Text = "Carrito:";
            // 
            // dgvCarrito
            // 
            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarrito.Location = new Point(547, 102);
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.ReadOnly = true;
            dgvCarrito.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCarrito.Size = new Size(413, 253);
            dgvCarrito.TabIndex = 3;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Location = new Point(808, 358);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(66, 19);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Total: $0";
            // 
            // btnEliminarItem
            // 
            btnEliminarItem.BackColor = Color.DarkRed;
            btnEliminarItem.FlatAppearance.BorderSize = 0;
            btnEliminarItem.FlatStyle = FlatStyle.Flat;
            btnEliminarItem.ForeColor = Color.White;
            btnEliminarItem.Location = new Point(707, 380);
            btnEliminarItem.Name = "btnEliminarItem";
            btnEliminarItem.Size = new Size(95, 27);
            btnEliminarItem.TabIndex = 1;
            btnEliminarItem.Text = "Quitar item";
            btnEliminarItem.UseVisualStyleBackColor = false;
            btnEliminarItem.Click += btnEliminarItem_Click;
            // 
            // btnFinalizar
            // 
            btnFinalizar.BackColor = Color.DarkBlue;
            btnFinalizar.FlatAppearance.BorderSize = 0;
            btnFinalizar.FlatStyle = FlatStyle.Flat;
            btnFinalizar.ForeColor = Color.White;
            btnFinalizar.Location = new Point(808, 380);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(152, 27);
            btnFinalizar.TabIndex = 0;
            btnFinalizar.Text = "Finalizar Venta";
            btnFinalizar.UseVisualStyleBackColor = false;
            btnFinalizar.Click += btnFinalizar_Click;
            // 
            // Ventas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1295, 626);
            Controls.Add(btnFinalizar);
            Controls.Add(btnEliminarItem);
            Controls.Add(lblTotal);
            Controls.Add(dgvCarrito);
            Controls.Add(label4);
            Controls.Add(btnAgregar);
            Controls.Add(txtCantidad);
            Controls.Add(label3);
            Controls.Add(cmbProductos);
            Controls.Add(label2);
            Controls.Add(cmbClientes);
            Controls.Add(label1);
            Name = "Ventas";
            Text = " ";
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private ComboBox cmbClientes;
        private Label label2;
        private ComboBox cmbProductos;
        private Label label3;
        private TextBox txtCantidad;
        private Button btnAgregar;
        private Label label4;
        private DataGridView dgvCarrito;
        private Label lblTotal;
        private Button btnEliminarItem;
        private Button btnFinalizar;
    }
}