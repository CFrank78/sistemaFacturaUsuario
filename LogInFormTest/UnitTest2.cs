using Microsoft.VisualStudio.TestTools.UnitTesting;
using sistemaFacturaUsuario;
using System;
using System.Windows.Forms;

namespace LogInFormTest
{
    [TestClass]
    public class creacionUsuariotest
    {          
        [TestMethod]
        public void ValidaBotonRegreso()
        {
            var testUsuario = new creacionUsuario();
            testUsuario.btnRegresar_Click(null, EventArgs.Empty);
            Assert.IsTrue(testUsuario.validarboton);
        }
        [TestMethod]
        public void validarCampos_TodosLosCamposLlenos_RetornarTrue()
        {
            validador validador = new validador();
            string nombre = "Juan";
            string apellido1 = "Perez";
            string apellido2 = "Hernadez";
            string telefono = "6663332221";
            string celular = "6663332221";
            string calle = "calle 1";
            string numerocasa = "1234";
            int codigopostal = 3;

            bool resultado = validador.validarCampos(nombre, apellido1, apellido2, telefono, celular, calle, numerocasa, codigopostal);

            Assert.IsTrue(resultado);
        }
        [TestMethod]
        public void validarCampos_CampoFaltante_RetornarFalse()
        {
            validador validador = new validador();
            string nombre = "";
            string apellido1 = "Perez";
            string apellido2 = "Hernadez";
            string telefono = "6663332221";
            string celular = "6663332221";
            string calle = "calle 1";
            string numerocasa = "1234";
            int codigopostal = 3;

            bool resultado = validador.validarCampos(nombre, apellido1, apellido2, telefono, celular, calle, numerocasa, codigopostal);

            Assert.IsFalse(resultado);
        }
        [TestMethod]
        public void validarCampos_ComboBoxsinSeleccionar_RetornarTrue()
        {
            validador validador = new validador();
            string nombre = "Juan";
            string apellido1 = "Perez";
            string apellido2 = "Hernadez";
            string telefono = "6663332221";
            string celular = "6663332221";
            string calle = "calle 1";
            string numerocasa = "1234";
            int codigopostal = 0;

            bool resultado = validador.validarCampos(nombre, apellido1, apellido2, telefono, celular, calle, numerocasa, codigopostal);

            Assert.IsFalse(resultado);
        }




    }



    
}
