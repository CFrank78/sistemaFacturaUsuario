using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dominio;

namespace sistemaFacturaUsuario
{
    public partial class logIn : Form
    {
       

        public logIn()
        {
            InitializeComponent();
            
        }

        private void txtConstrasena_Enter(object sender, EventArgs e)
        {
            txtConstrasena.UseSystemPasswordChar = true;
        }

        public void btnLogIn_Click(object sender, EventArgs e)
        {
            if (txtUsuarioLI.Text != "")
            {
                if (txtConstrasena.Text != "")
                {
                    UsuarioModelo userlogin = new UsuarioModelo();
                    var validLogIn = userlogin.LogInUser(txtUsuarioLI.Text, txtConstrasena.Text);
                    if (validLogIn == true)
                    {
                        menuPrincipal mainmenu = new menuPrincipal();
                        mainmenu.Show();
                        this.Hide();
                    }
                    else msgError("Usuario o Contraseña incorrectos");
                    txtConstrasena.Clear();
                    txtUsuarioLI.Clear();
                }
                else msgError("Ingrese una contraseña");              
            }
            else msgError("Ingrese un Ususario");

            
        }
        public void msgError(string msg)
        {
            lblError.Text = msg;
            lblError.Visible = true;
        }

        private void logIn_Load(object sender, EventArgs e)
        {

        }

        
    }
}
