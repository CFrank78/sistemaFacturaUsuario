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
    public partial class cambiarContra : Form
    {
        UsuarioModelo usuarioModelo = new UsuarioModelo();
        public cambiarContra()
        {
            InitializeComponent();
        }
        private void verempleadoCambiarContra()
        {
            
            dgvUsuarios.DataSource = usuarioModelo.verempleadoCambiarContra();
        }
        private void cambiarContra_Load(object sender, EventArgs e)
        {
            verempleadoCambiarContra();
        }

        private void dgvUsuarios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtIDuser.Text = dgvUsuarios.CurrentRow.Cells[0].Value.ToString();
            
        }
        private void btnCambiarContra_Click(object sender, EventArgs e)
        {
            usuarioModelo.cambiarContra(Convert.ToInt32(txtIDuser.Text), txtNuevaContra.Text);
            MessageBox.Show("Usuario modificado correctamente");
            ListaUsuariosVentana listaUsuarios = new ListaUsuariosVentana();
            listaUsuarios.ShowDialog();
            this.Hide();
        }
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            ListaUsuariosVentana listaUsuarios = new ListaUsuariosVentana();
            listaUsuarios.ShowDialog();
            this.Hide();
        }
    }
}
