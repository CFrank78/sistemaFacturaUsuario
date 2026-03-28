using Microsoft.VisualStudio.TestTools.UnitTesting;
using sistemaFacturaUsuario;
using System;

namespace LogInFormTest
{
    [TestClass]
    public class validarBackUp
    {
        [TestMethod]
        public void validacampo_rutallena_RetornaTrue()
        {
            validador3 validador = new validador3();
            string ruta = "C:\\Users\\manff\\Documents\\Clase\\Ingenieria de software 1\\backupsdb\\";
            bool resultado = validador.validarCampos(ruta);

            Assert.IsTrue(resultado);
        }
        [TestMethod]
        public void validacampo_rutallena_RetornaFalse()
        {
            validador3 validador = new validador3();
            string ruta = " ";
            bool resultado = validador.validarCampos(ruta);

            Assert.IsFalse(resultado);
        }
        [TestMethod]
        public void ValidaBotonseleccion()
        {
            var backup = new backupdatabase();
            backup.btnRutaBackup_Click(null, EventArgs.Empty);
            Assert.IsTrue(backup.validarboton);
        }
    }
}
