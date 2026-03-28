using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Windows.Forms;
using System;
using Moq;
using Dominio;
using sistemaFacturaUsuario;

namespace LogInFormTest
{
    [TestClass]
    public class LoginFormTests
    {
        private logIn loginForm;
        [TestInitialize]
        public void Setup()
        {
            loginForm = new logIn();
            var lblError = loginForm.Controls["lblError"] as Label;
            if (lblError != null)
            {
                lblError.Visible = false;
                lblError.Text = ""; 
            }
        }
        [TestMethod]
        public void TestMsgError_DisplaysCorrectMessage()
        {
            string expectedMessage = "Test Error Message";

            loginForm.msgError(expectedMessage);

            var lblError = loginForm.Controls["lblError"] as Label;
            Assert.IsNotNull(lblError, "El control lblError no se encuentra en el formulario.");

            Assert.AreEqual(expectedMessage, lblError.Text, "El mensaje de error no coincide.");
        }
        [TestMethod]
        public void TestBtnLogIn_Click_EmptyUser_ShowsError()
        {
            var loginForm = new logIn();
            loginForm.Controls["txtUsuarioLI"].Text = ""; 
            loginForm.Controls["txtConstrasena"].Text = "validPassword";
            loginForm.btnLogIn_Click(null, EventArgs.Empty);

            var lblError = loginForm.Controls["lblError"] as Label;
            Assert.IsNotNull(lblError, "El control lblError no se encuentra en el formulario.");
            Assert.AreEqual("Ingrese un Ususario", lblError.Text, "El mensaje de error no es el esperado.");
        }
    }   
}
