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
    public partial class modificarUsuario : Form
    {
        UsuarioModelo usuarioModelo = new UsuarioModelo();
        public modificarUsuario(int ID, string Nombre, string Apellido1, string Apellido2, string Calle, string NumeroCasa)
        {
            InitializeComponent();
            txtIDUsuario.Text = ID.ToString();
            txtNombre.Text = Nombre;
            txtApellido1.Text = Apellido1;
            txtApellido2.Text = Apellido2;
            txtCalle.Text = Calle;
            txtNumeroCasa.Text = NumeroCasa;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            validador2 validador = new validador2();//  prueba unitaria
            if (!validador.validarCampos(txtNombre.Text, txtApellido1.Text, txtApellido2.Text, txtCalle.Text, txtNumeroCasa.Text))
            {
                return;
            }
            usuarioModelo.modificarUsuario(txtNombre.Text, txtApellido1.Text, txtApellido2.Text, txtCalle.Text, txtNumeroCasa.Text, Convert.ToInt32(txtIDUsuario.Text));
            MessageBox.Show("Se modifico al usuario correctamente");
            listaUsuarios listaUsuarios = new listaUsuarios();
            listaUsuarios.Show();
            this.Hide();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            listaUsuarios listaUsuarios = new listaUsuarios();
            listaUsuarios.Show();
            this.Hide();
        }
    }
    public class validador2
    {
        public bool validarCampos(string nombre, string apellido1, string apellido2, string calle, string numerocasa)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido1) || string.IsNullOrWhiteSpace(apellido2)
             || string.IsNullOrWhiteSpace(calle) || string.IsNullOrWhiteSpace(numerocasa))
            {
                return false;
            }
            
            return true;
        }
    }
}
