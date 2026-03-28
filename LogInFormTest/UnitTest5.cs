using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Windows.Forms;
using sistemaFacturaUsuario;


namespace LogInFormTest
{
    [TestClass]
    public class reporteFacturatest
    {
        [TestMethod]
        public void Exportar_NoHayDatos_MuestraMensajeDeError()
        {
            var formulario = new reporteFactura();

            formulario.HistorialFacturaDataGridView = new DataGridView();

            formulario.btnExportar_Click(null, null);

            Assert.AreEqual("No hay datos", formulario.MensajeErrorMostrado);
        }
    }
}
