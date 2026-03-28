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
    public partial class ListaUsuariosVentana : Form
    {
        public ListaUsuariosVentana()
        {
            InitializeComponent();
        }
        private void verempleados()
        {
            UsuarioModelo usuarioModelo = new UsuarioModelo();
            dgvLogIn.DataSource = usuarioModelo.verempleado();
        }
        private void ListaUsuarios_Load(object sender, EventArgs e)
        {
            verempleados();
        }
        private void btnCrearUsuario_Click(object sender, EventArgs e)
        {
            crearLogIn crearLogIn = new crearLogIn();
            crearLogIn.Show();
            this.Hide();
        }
        private void btnContrasena_Click(object sender, EventArgs e)
        {
            cambiarContra cambiarContra = new cambiarContra();
            cambiarContra.Show();
            this.Hide();
        }
        private void btnMenuPrincipal_Click(object sender, EventArgs e)
        {
            Administracion administracion = new Administracion();
            administracion.Show();
            this.Hide();
        }
    }
}
