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

namespace sistemaFacturaUsuario.Administrativo
{
    public partial class Tarifas : Form
    {
        UsuarioModelo usuarioModelo = new UsuarioModelo();
        public Tarifas()
        {
            InitializeComponent();
        }
        private void Tarifas_Load(object sender, EventArgs e)
        {
            dgvTarifas.DataSource = usuarioModelo.verTarifas();

            
        }
        private void btnAgregarTarifa_Click(object sender, EventArgs e)
        {
            decimal Tarifa = decimal.Parse(txtTarifa.Text);
            usuarioModelo.agregarTarifa(Tarifa);
            MessageBox.Show("Tarifa Agregada");
            dgvTarifas.DataSource = usuarioModelo.verTarifas();
        }
        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            DataGridViewRow r = dgvTarifas.SelectedRows[0];
            int IDTarifa = int.Parse(r.Cells[0].Value.ToString());
            usuarioModelo.desactivarTarifa(IDTarifa);
            MessageBox.Show("Tarifa Desactivada");
            dgvTarifas.DataSource = usuarioModelo.verTarifas();
        }

        private void cbxMostrarInactivas_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarDataGrid();
        }

        private void ActualizarDataGrid()
        {
            if (!cbxMostrarInactivas.Checked)
            {
                dgvTarifas.DataSource = usuarioModelo.verTarifas();
            }
            else
            {
                dgvTarifas.DataSource = usuarioModelo.verTarifasCompleta();
            }
        }
        private void btnActivar_Click(object sender, EventArgs e)
        {
            DataGridViewRow r = dgvTarifas.SelectedRows[0];
            int IDTarifa = int.Parse(r.Cells[0].Value.ToString());
            usuarioModelo.activarTarifa(IDTarifa);
            MessageBox.Show("Tarifa Activada");
            dgvTarifas.DataSource = usuarioModelo.verTarifas();
        }
        private void btnRegrear_Click(object sender, EventArgs e)
        {
            Administracion administracion = new Administracion();
            administracion.Show();
            this.Hide();
        }
    }
}
