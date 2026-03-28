using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Coneccion;

namespace Dominio
{
    public class UsuarioModelo
    {
        

        UserData userdata = new UserData();
        
        public bool LogInUser(string UserLogIn, string Contrasena)
        {
            return userdata.LogIn(UserLogIn, Contrasena);
        }

        public DataTable verempleado()
        {
            DataTable dataTable = new DataTable();
            dataTable= userdata.verempleado();
            return dataTable;
        }

        public DataTable verempleadoCambiarContra()
        {
            DataTable dataTable = new DataTable();
            dataTable = userdata.verempleadoCambiarContra();
            return dataTable;
        }

        public void agregarLogin(string Nombre, string Apellido, string UserLogIn, string Contrasena,
            int IDDepartamento, int IDRol )
        {
            userdata.agregarlogin(Nombre, Apellido, UserLogIn, Contrasena, IDDepartamento, IDRol);
        }

        public void cambiarContra(int IDLogIn, string Contrasena)
        {
            userdata.cambiarContra(IDLogIn, Contrasena);
        }

        public void Backup(string location)
        {
            userdata.Backup(location);
        }

        public DataTable verUsuario()
        {
            DataTable dataTable = new DataTable();
            dataTable= userdata.verUsuario();
            return dataTable;
        }

        public DataTable verUsuarioBuscar(string Nombre, string Apellido1)
        {
            DataTable dataTable = new DataTable();
            dataTable = userdata.verUsuarioBuscar(Nombre, Apellido1);
            return dataTable;
        }

        public void agregarUsuario(string Nombre, string Apellido1, string Apellido2, string Telefono, string Celular, string Calle, string NumeroCasa, int IDcodigoPostal)
        {
            userdata.agregarUsuario(Nombre, Apellido1, Apellido2, Telefono, Celular, Calle, NumeroCasa, IDcodigoPostal);
        }

        public void modificarUsuario(string Nombre, string Apellido1, string Apellido2, string Calle, string NumeroCasa, int IDUsuario)
        {
            userdata.modificarUsuario( Nombre, Apellido1, Apellido2, Calle, NumeroCasa, IDUsuario);
        }

        public DataTable verTarifas()
        {
            DataTable dataTable = new DataTable();
            dataTable = userdata.verTarifas();
            return dataTable;
        }

        public DataTable verTarifasCompleta()
        {
            DataTable dataTable = new DataTable();
            dataTable = userdata.verTarifasCompleta();
            return dataTable;
        }

        public void agregarTarifa(decimal Tarifa)
        {
            userdata.agregarTarifa(Tarifa);
        }

        public void desactivarTarifa(int IDTarifa)
        {
            userdata.desactivarTarifa(IDTarifa);
        }

        public void activarTarifa(int IDTarifa)
        {
            userdata.activarTarifa(IDTarifa);
        }

        public DataTable verHistorialFactura()
        {
            DataTable dataTable = new DataTable();
            dataTable = userdata.verHistorialFactura();
            return dataTable;
        }

        public DataTable verHistorialFacturaBusqueda(string Nombre, string Apellido1, string Apellido2, string descripcion , decimal? MontoMin, decimal? MontoMax)
        {
            DataTable dataTable = new DataTable();
            dataTable = userdata.verHistorialFacturaBusqueda(Nombre, Apellido1, Apellido2, descripcion, MontoMin, MontoMax);
            return dataTable;
        }

        public DataTable verUsuarioLectura()
        {
            DataTable dataTable = new DataTable();
            dataTable = userdata.verUsuarioLectura();
            return dataTable;
        }

        public DataSet Tarifacb()
        {
            DataSet dataSet = new DataSet();
            dataSet = userdata.Tarifacb();
            return dataSet;
        }

        public void crearPago(int IDLectura, decimal Monto, int IDTarifa)
        {
            userdata.crearPago(IDLectura, Monto, IDTarifa);
        }
    }


}
