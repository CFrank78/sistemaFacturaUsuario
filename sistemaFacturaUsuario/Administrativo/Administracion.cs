using sistemaFacturaUsuario.Administrativo;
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
    public partial class Administracion : Form
    {
        public Administracion()
        {
            InitializeComponent();
        }

        private void btnLogins_Click(object sender, EventArgs e)
        {
            ListaUsuariosVentana listaUsuariosVentana = new ListaUsuariosVentana();
            listaUsuariosVentana.Show();
            this.Hide();
        }

        private void btnBackUp_Click(object sender, EventArgs e)
        {
            backupdatabase backupdatabase = new backupdatabase();
            backupdatabase.ShowDialog();

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            menuPrincipal menuPrincipal = new menuPrincipal();
            menuPrincipal.Show();
            this.Hide();
        }

        private void btnTarifas_Click(object sender, EventArgs e)
        {
            Tarifas tarifas = new Tarifas();
            tarifas.Show();
            this.Hide();
        }
    }
}
