using Dominio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sistemaFacturaUsuario
{
    public partial class creacionUsuario : Form
    {
        UsuarioModelo usuarioModelo = new UsuarioModelo();
        public creacionUsuario()
        {
            InitializeComponent();
        }
        public bool validarboton; // prueba unitaria
        public void button1_Click(object sender, EventArgs e)
        {
            validador validador = new validador();//prueba unitaria
            if (!validador.validarCampos(txtNombre.Text,txtApellido1.Text,txtApellido2.Text,txtTelefono.Text,txtCelular.Text,txtCalle.Text,txtNumeroCasa.Text,cbCodigoPostal.SelectedIndex))
            {
                return;
            }
            usuarioModelo.agregarUsuario(txtNombre.Text, txtApellido1.Text, txtApellido2.Text, txtTelefono.Text, txtCelular.Text,
                txtCalle.Text, txtNumeroCasa.Text, cbCodigoPostal.SelectedIndex);
            MessageBox.Show("Usuario Creado Correctamente");
            listaUsuarios listaUsuarios = new listaUsuarios();
            listaUsuarios.Show();
            this.Hide();

        }
        public void btnRegresar_Click(object sender, EventArgs e)
        {
            listaUsuarios listaUsuarios = new listaUsuarios();
            listaUsuarios.Show();
            this.Hide();
            validarboton = true;
        }
    }
    public class validador // prueba unitaria
    {
        public bool validarCampos(string nombre, string apellido1, string apellido2, string telefono, string celular, string calle, string numerocasa, int codigopostal)
        {
            if(string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido1) || string.IsNullOrWhiteSpace(apellido2)
                || string.IsNullOrWhiteSpace(telefono) || string.IsNullOrWhiteSpace(celular) || string.IsNullOrWhiteSpace(calle) || string.IsNullOrWhiteSpace(numerocasa))
            {
                return false;
            }
            if(codigopostal == 0)
            {
                return false;
            }
            return true;
        }
    }
    
}
