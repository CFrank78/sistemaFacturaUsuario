using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Windows.Forms;
using sistemaFacturaUsuario;


namespace LogInFormTest
{
    [TestClass]
    public class validarModificarUser
    {
        [TestMethod]
        public void validarCampos_CamposLlenos_RetornarTrue()
        {
            validador2 validador = new validador2();
            string nombre = "Juan";
            string apellido1 = "Perez";
            string apellido2 = "Hernadez";
            string calle = "calle 1";
            string numerocasa = "1234";

            bool resultado = validador.validarCampos(nombre, apellido1, apellido2, calle, numerocasa);

            Assert.IsTrue(resultado);
        }
        [TestMethod]
        public void validarCampos_Faltante_RetornarFalse()
        {
            validador2 validador = new validador2();
            string nombre = "";
            string apellido1 = "Perez";
            string apellido2 = "Hernadez";
            string calle = "calle 1";
            string numerocasa = "1234";


            bool resultado = validador.validarCampos(nombre, apellido1, apellido2, calle, numerocasa);

            Assert.IsFalse(resultado);
        }
    }

}
