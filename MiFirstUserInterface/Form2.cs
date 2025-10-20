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
    public partial class Form2 : System.Windows.Forms.Form
    {

        private FormLogin formLogin;

        public Form2(FormLogin login)
        {
            InitializeComponent();
            this.formLogin = login;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string usuario = txtUsuario.Text.Trim();
            string email = txtEmail.Text.Trim();
            string pass = txtContraseña.Text;

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }


            if (DatosUsuarios.ListaUsuarios.Any(u => u.UsuarioLogin.Equals(usuario, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Ese nombre de usuario ya existe. Elige otro.");
                return;
            }

            DatosUsuarios.ListaUsuarios.Add(new Usuario
            {
                Nombre = nombre,
                UsuarioLogin = usuario,
                Email = email,
                Contrasena = pass
            });

            MessageBox.Show("Registrado correctamente. Ya puedes iniciar sesión.");
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            formLogin.Show();
            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtUsuario.Clear();
            txtEmail.Clear();
            txtContraseña.Clear();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
