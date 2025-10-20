using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiFirstUserInterface
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Hide();

            using (Form2 registro = new Form2(this))
            {
                registro.ShowDialog();
            }

            this.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuarioLogin = txtUsuario.Text.Trim();
            string pass = txtContraseña.Text;

            var usuario = DatosUsuarios.ListaUsuarios
                         .FirstOrDefault(u => u.UsuarioLogin.Equals(usuarioLogin, StringComparison.OrdinalIgnoreCase)
                                           && u.Contrasena == pass);
            if (usuario != null)
            {
                FormBienvenida bienvenida = new FormBienvenida(usuario.Nombre);
                bienvenida.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
            }
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {

        }


    }
}
