using Microsoft.VisualStudio.TestTools.UnitTesting;
using sistemaFacturaUsuario;
using System;
using System.Reflection;
using System.Windows.Forms;

namespace LogInFormTest
{
    [TestClass]
    public class crearFacturatest
    {
        [TestMethod]
        public void BtnRegresar_Click_AbreMenuPrincipalYOcultaFormularioActual()
        {
            var formularioActual = new reporteFactura();

            var metodoBtnRegresar = formularioActual.GetType().GetMethod("btnRegresar_Click", BindingFlags.NonPublic | BindingFlags.Instance);

            Assert.IsNotNull(metodoBtnRegresar, "El método btnRegresar_Click no se encontró en el formulario.");

            metodoBtnRegresar.Invoke(formularioActual, new object[] { null, EventArgs.Empty });

            var formularioMenu = Application.OpenForms["menuPrincipal"];
            Assert.IsNotNull(formularioMenu, "El formulario menuPrincipal no se abrió.");

            Assert.IsFalse(formularioActual.Visible, "El formulario actual no se ocultó.");
        }
    }
}
