using El_Tornillo_Feliz.Helpers;
using El_Tornillo_Feliz.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace El_Tornillo_Feliz.Forms
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("Por favor ingresa usuario y contraseña.",
                    "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Inicializar datos en memoria
            DataStore.Inicializar();

            // Abrir ventana principal y ocultar el login
            Main mainForm = new Main();
            mainForm.Show();
            this.Hide();

            // Cuando se cierre el main, cerrar toda la app
            mainForm.FormClosed += (s, args) => this.Close();
        }
    }
}
