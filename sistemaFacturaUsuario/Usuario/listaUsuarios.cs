using Dominio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sistemaFacturaUsuario
{
    public partial class listaUsuarios : Form
    {
        UsuarioModelo usuarioModelo = new UsuarioModelo();

        public listaUsuarios()
        {
            InitializeComponent();
        }
        public void verUsuario()
        {
            dgvUsuarios.DataSource = usuarioModelo.verUsuario();
        }
        private void listaUsuarios_Load(object sender, EventArgs e)
        {
            if (txtNombre.Text != null) 
            {

                verUsuario();
            }
            else
            {
                btnBuscar.PerformClick();
            }     
        }
        private void btnCrearUsuario_Click(object sender, EventArgs e)
        {
            creacionUsuario creacionUsuario = new creacionUsuario();
            creacionUsuario.Show();
            this.Hide();
        }
        private void btnModificarUsuario_Click(object sender, EventArgs e)
        {

            if (dgvUsuarios.SelectedRows.Count == 1)
            {
                
                DataGridViewRow r = dgvUsuarios.SelectedRows[0];
                int ID = int.Parse(r.Cells["IDUsuario"].Value.ToString());
                string Nombre = r.Cells["Nombre"].Value.ToString();
                string Apellidos = r.Cells["Apellidos"].Value.ToString();
                string[] partes = Apellidos.Split(new[] { ' ' }, 2);
                string Apellido1 = partes[0];
                string Apellido2 = partes[1];
                string Direccion = r.Cells["Direccion"].Value.ToString();
                string[] partesDireccion = Direccion.Split(new[] { ' ' }, 2);
                string Calle = partesDireccion[0];
                string NumeroCasa = partesDireccion[1];
                
                modificarUsuario modificarUsuario = new modificarUsuario(ID,Nombre, Apellido1,Apellido2,Calle,NumeroCasa);
                modificarUsuario.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("Selecciona un Usuario");
            }
        }
        private void btnMenuPrincipal_Click(object sender, EventArgs e)
        {
            menuPrincipal menuPrincipal = new menuPrincipal();
            menuPrincipal.Show();
            this.Hide();
        }
        private void btnBuscar_Click(object sender, EventArgs e)//pruevaunitaria
        {
            dgvUsuarios.DataSource = usuarioModelo.verUsuarioBuscar(txtNombre.Text, txtApellido1.Text);         
        }
    }
}
