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
    public partial class reporteFactura : Form
    {
        UsuarioModelo usuarioModelo = new UsuarioModelo();

        public reporteFactura()
        {
            InitializeComponent();
        }

        public void reporteFactura_Load(object sender, EventArgs e)
        {
            dgvHistorialFactura.DataSource = usuarioModelo.verHistorialFactura();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string apellido1 = txtApellido1.Text.Trim();
            string apellido2 = txtApellido2.Text.Trim();

            string descripcion = cbDescripcion.SelectedIndex > 0 ? cbDescripcion.GetItemText(cbDescripcion.SelectedItem): null;

            decimal montoMin = decimal.TryParse(txtmontoMinimo.Text, out decimal tempMontoMin) ? tempMontoMin : 0;
            decimal montoMax = decimal.TryParse(txtMontoMaximo.Text, out decimal tempMontoMax) ? tempMontoMax : 1000000000;

            dgvHistorialFactura.DataSource = usuarioModelo.verHistorialFacturaBusqueda(nombre,apellido1,apellido2,descripcion,montoMin,montoMax);
        }

        public string MensajeErrorMostrado { get; private set; } //prueba unitaria

        public void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvHistorialFactura.Rows.Count > 0)
            {
                Microsoft.Office.Interop.Excel.ApplicationClass MExcel = new Microsoft.Office.Interop.Excel.ApplicationClass();
                MExcel.Application.Workbooks.Add(Type.Missing);

                // Encabezados
                for (int i = 1; i < dgvHistorialFactura.Columns.Count + 1; i++)
                {
                    MExcel.Cells[1, i] = dgvHistorialFactura.Columns[i - 1].HeaderText;
                }

                // Filas de datos
                for (int i = 0; i < dgvHistorialFactura.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvHistorialFactura.Columns.Count; j++)
                    {
                        var cellValue = dgvHistorialFactura.Rows[i].Cells[j].Value;

                        // Verificar si cellValue es null
                        if (cellValue != null)
                        {
                            MExcel.Cells[i + 2, j + 1] = cellValue.ToString();
                        }
                        else
                        {
                            // Opcional: Puedes decidir qué hacer si el valor es null
                            MExcel.Cells[i + 2, j + 1] = " "; // O puedes poner un valor por defecto
                        }
                    }
                }

                MExcel.Columns.AutoFit();
                MExcel.Rows.AutoFit();
                MExcel.Columns.Font.Size = 12;
                MExcel.Visible = true;
            }
            else
            {
                MensajeErrorMostrado = "No hay datos"; // prueba unitaria
                MessageBox.Show("No hay datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            menuPrincipal menuPrincipal = new menuPrincipal();
            menuPrincipal.Show();
            this.Hide();
        }
        // prueba unitaria
        public DataGridView HistorialFacturaDataGridView
        {
            get { return dgvHistorialFactura; }
            set { dgvHistorialFactura = value; }
        }
    }
}
