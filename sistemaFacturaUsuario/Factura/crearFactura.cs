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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using System.IO;

namespace sistemaFacturaUsuario
{
    public partial class crearFactura : Form
    {
        UsuarioModelo usuarioModelo = new UsuarioModelo();
        public crearFactura()
        {
            InitializeComponent();
        }

        private void crearFactura_Load(object sender, EventArgs e)
        {
            dgvUsuarioLectura.DataSource = usuarioModelo.verUsuarioLectura();
            DataSet ds = usuarioModelo.Tarifacb();
            cbTarifa.Items.Clear();
            cbTarifa.DataSource = ds.Tables[0];
            cbTarifa.DisplayMember = "tarifaPorMetroCubico"; // El campo que se mostrará
            cbTarifa.ValueMember = "IDTarifa";
        }


        public void dgvUsuarioLectura_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtNombre.Text = dgvUsuarioLectura.CurrentRow.Cells[1].Value.ToString();
            txtApellidos.Text = dgvUsuarioLectura.CurrentRow.Cells[2].Value.ToString();
            txtDireccion.Text = dgvUsuarioLectura.CurrentRow.Cells[3].Value.ToString();
            txtLectura.Text = dgvUsuarioLectura.CurrentRow.Cells[5].Value.ToString();
        }

        private void btnCrearFactura_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("Seleccione un usuario de la lista");
            }
            else
            {


                string nombre = txtNombre.Text;
                string apellido = txtApellidos.Text;
                string direccion = txtDireccion.Text;
                string fecha = DateTime.Now.ToString("dd-MM-yyyy");
                string lectura = txtLectura.Text;
                string tarifa = cbTarifa.GetItemText(cbTarifa.SelectedItem);
                string fechalectura = dgvUsuarioLectura.CurrentRow.Cells[6].Value.ToString();
                double IVA = double.Parse(lectura) * 0.16;
                double subtotal = double.Parse(lectura) * double.Parse(tarifa);
                double total = IVA + subtotal;
                int IDLectura = int.Parse(dgvUsuarioLectura.CurrentRow.Cells[4].Value.ToString());
                int IDTarifa = (int)cbTarifa.SelectedValue;

                SaveFileDialog guardar = new SaveFileDialog();
                guardar.FileName = DateTime.Now.ToString("ddMMyyyymmss") + ".pdf";

                string paginahtml_texto = Properties.Resources.documentopdf.ToString();
                paginahtml_texto = paginahtml_texto.Replace("@Nombre", nombre + " " + apellido);
                paginahtml_texto = paginahtml_texto.Replace("@DIRECCION", direccion);
                paginahtml_texto = paginahtml_texto.Replace("@FECHA", fecha);
                paginahtml_texto = paginahtml_texto.Replace("@FECHADELECTURA", fechalectura);
                paginahtml_texto = paginahtml_texto.Replace("@LECTURA", lectura);
                paginahtml_texto = paginahtml_texto.Replace("@TARIFA", tarifa);
                paginahtml_texto = paginahtml_texto.Replace("@IVA", IVA.ToString());
                paginahtml_texto = paginahtml_texto.Replace("@TOTAL", total.ToString());

                if (guardar.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream stream = new FileStream(guardar.FileName, FileMode.Create))
                    {
                        Document pdfDoc = new Document(PageSize.A4, 25, 25, 25, 25);
                        PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
                        pdfDoc.Open();
                        pdfDoc.Add(new Phrase(""));
                        iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(Properties.Resources.logo,
                            System.Drawing.Imaging.ImageFormat.Png);
                        img.ScaleToFit(80, 60);
                        img.Alignment = iTextSharp.text.Image.UNDERLYING;
                        img.SetAbsolutePosition(pdfDoc.LeftMargin, pdfDoc.Top - 60);
                        pdfDoc.Add(img);
                        using (StringReader sr = new StringReader(paginahtml_texto))
                        {
                            XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
                        }
                        usuarioModelo.crearPago(IDLectura, (decimal)total, IDTarifa);
                        pdfDoc.Close();
                        stream.Close();
                    }
                }
            }

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            menuPrincipal menuPrincipal = new menuPrincipal();
            menuPrincipal.Show();
            this.Hide();
        }


    }
    
}
