using Dominio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sistemaFacturaUsuario
{
    public partial class crearLogIn : Form
    {
        public crearLogIn()
        {
            InitializeComponent();
        }
        private void btnCrearLogin_Click(object sender, EventArgs e)
        {
            UsuarioModelo usuarioModelo = new UsuarioModelo();
            if (txtContrasena.Text == txtContrasenaconf.Text)
            {
                usuarioModelo.agregarLogin(txtNombre.Text, txtApellido.Text, txtUser.Text, txtContrasena.Text,
                    cbDepartamento.SelectedIndex, cbRol.SelectedIndex);
                MessageBox.Show("Usuario creado correctamente");
                ListaUsuariosVentana listaUsuarios = new ListaUsuariosVentana();
                listaUsuarios.ShowDialog();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Las contraseñas no coinciden");
            }
        }
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            ListaUsuariosVentana listaUsuarios = new ListaUsuariosVentana();
            listaUsuarios.ShowDialog();
            this.Hide();
        }
    }
}
