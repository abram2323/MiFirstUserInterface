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
    public partial class FormBorrarElemento : Form
    {
        private Mascota mascotaEncontrada;
        public FormBorrarElemento()
        {
            InitializeComponent();
        }

        private void FormBorrarElemento_Load(object sender, EventArgs e)
        {
            ActualizarLista();
        }

        private void ActualizarListaMascotas()
        {
            // Limpiamos el ListBox y lo llenamos con los nombres de las mascotas actuales
            listBoxMascotas.DataSource = null;
            listBoxMascotas.DataSource = DatosMascotas.ListaMascotas.Select(m => m.Nombre).ToList();
        }

        private void ActualizarLista()
        {
            listBoxMascotas.DataSource = null;
            listBoxMascotas.DataSource = DatosMascotas.ListaMascotas;
            listBoxMascotas.DisplayMember = "Nombre";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string nombre = txtBuscarNombre.Text.Trim();

            var mascota = DatosMascotas.ListaMascotas
                .FirstOrDefault(m => m.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (mascota != null)
            {
                btnBorrar.Enabled = true;
                listBoxMascotas.SelectedItem = mascota; 
                MessageBox.Show($"Mascota '{nombre}' encontrada.", "Resultado de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                btnBorrar.Enabled = false;          
                MessageBox.Show($"Mascota '{nombre}' no encontrada.", "Resultado de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtBuscarNombre.Text.Trim();

            var mascota = DatosMascotas.ListaMascotas
                .FirstOrDefault(m => m.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (mascota != null)
            {
               
                DatosMascotas.ListaMascotas.Remove(mascota);

                
                ActualizarLista();

                MessageBox.Show($"Mascota '{nombre}' eliminada correctamente.");

               
                txtBuscarNombre.Text = string.Empty;
                lblResultado.Text = "";
                btnBorrar.Enabled = false;
            }
            else
            {
                MessageBox.Show("No se encontró esa mascota para eliminar.");
            }
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEdad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTipo_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBoxMascotas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
