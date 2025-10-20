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
    public partial class FormBienvenida : Form
    {

        private string usuarioNombre;

        public FormBienvenida(string nombreUsuario)
        {
            InitializeComponent();
            usuarioNombre = nombreUsuario;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormBorrarElemento fBor = new FormBorrarElemento();
            fBor.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormNuevoElemento fnuevo = new FormNuevoElemento();
            fnuevo.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormActualizarElemento fAct = new FormActualizarElemento();
            fAct.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormLogin login = new FormLogin();
            login.Show();
            this.Close();
        }

        private void lblBienvenido_Click(object sender, EventArgs e)
        {
            
        }

        private void FormBienvenida_Load(object sender, EventArgs e)
        {
            lblBienvenido.Text = $"Bienvenido, {usuarioNombre}";
        }


    }
}
