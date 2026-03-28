using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Common;

namespace sistemaFacturaUsuario
{
    public partial class menuPrincipal : Form
    {
        public menuPrincipal()
        {
            InitializeComponent();
        }


        public void btnEmpleados_Click(object sender, EventArgs e)
        {
            if(LoginCache.IDRol == 1)
            {
                Administracion administracion = new Administracion();
                administracion.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("No tienes permiso para acceder a esta ventana");
            }
            
        }

        private void menuPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            listaUsuarios listaUsuarios = new listaUsuarios();
            listaUsuarios.Show();
            this.Show();
        }

        private void btnReporteFactura_Click(object sender, EventArgs e)
        {
            reporteFactura reporteFactura = new reporteFactura();
            reporteFactura.Show();
            this.Hide();
        }

        private void btnCrearFactura_Click(object sender, EventArgs e)
        {
            crearFactura crearFactura = new crearFactura();
            crearFactura.Show();
            this.Hide();
        }
    }
}
