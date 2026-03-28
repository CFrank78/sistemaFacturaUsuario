using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dominio;

namespace sistemaFacturaUsuario
{
    public partial class backupdatabase : Form
    {
        public backupdatabase()
        {
            InitializeComponent();
        }

        


        private void btnCrearBUDB_Click(object sender, EventArgs e)
        {
            validador3 validador = new validador3();
            if (!validador.validarCampos(txtLocation.Text))
            {
                return;
            }
            UsuarioModelo usuarioModelo = new UsuarioModelo();
            try
            {
                usuarioModelo.Backup(txtLocation.Text);
                MessageBox.Show("BackUp creado correctamente");
            }
            catch(SqlException ex)
            {
                MessageBox.Show("Error Creado el backUp");
            }
        }
        public bool validarboton;

        public void btnRutaBackup_Click(object sender, EventArgs e)
        {
            validarboton = true;
            FolderBrowserDialog Carpeta = new FolderBrowserDialog();
            if (Carpeta.ShowDialog() == DialogResult.OK)
            {
                txtLocation.Text = Carpeta.SelectedPath + "\\" ;
            }

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    public class validador3
    {
        public bool validarCampos(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta))
            {
                return false;
            }

            return true;
        }
    }
}
