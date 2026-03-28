using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using Microsoft.SqlServer.Server;
using System.Configuration;
using Common;


namespace Coneccion
{
    public class UserData : ConeccionSQL
    {
        public bool LogIn(string UserLogIn, string Contrasena)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "select * from LogIns where UserLogIn = @UserLogIn and Contrasena = @Contrasena";
                    command.Parameters.AddWithValue("@UserLogIn", UserLogIn);
                    command.Parameters.AddWithValue("@Contrasena", Contrasena);
                    command.CommandType = System.Data.CommandType.Text;
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            LoginCache.IDRol = reader.GetInt32(6);
                        }
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }

        public DataTable verempleado()
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                DataTable dt = new DataTable();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "SELECT LI.IDLogIn, LI.Nombre, LI.Apellido, LI.UserLogIn, D.NombreDepartamento, R.NombreRol, LI.FechaHoraCreacion, LI.Activo " +
                        "FROM LogIns LI left join Departamento D on LI.IDDepartamento = D.IDdepartament " +
                        "left join Roles R on LI.IDRol = R.IDRoles WHERE LI.Activo = 'SI'";
                    SqlDataReader leer = command.ExecuteReader();
                    dt.Load(leer);
                    return dt;
                }
            }
        }

        public DataTable verempleadoCambiarContra()
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                DataTable dt = new DataTable();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "SELECT LI.IDLogIn, LI.Nombre, LI.Apellido, LI.UserLogIn, D.NombreDepartamento, R.NombreRol, LI.FechaHoraCreacion, LI.Activo " +
                        "FROM LogIns LI left join Departamento D on LI.IDDepartamento = D.IDdepartament " +
                        "left join Roles R on LI.IDRol = R.IDRoles";
                    SqlDataReader leer = command.ExecuteReader();
                    dt.Load(leer);
                    return dt;
                }
            }
        }

        public int agregarlogin(string Nombre, string Apellido, string UserLogIn, string Contrasena, 
            int IDDepartamento, int IDRol)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO LogIns (Nombre,Apellido,UserLogIn,Contrasena,IDDepartamento,IDRol,Activo)" +
                        "VALUES (@Nombre, @Apellido, @UserLogIn, @Contrasena, @IDDepartamento, @IDRol, 'SI')";
                    command.Parameters.AddWithValue("@Nombre", Nombre);
                    command.Parameters.AddWithValue("@Apellido", Apellido);
                    command.Parameters.AddWithValue("@UserLogIn", UserLogIn);
                    command.Parameters.AddWithValue("@Contrasena", Contrasena);
                    command.Parameters.AddWithValue("@IDDepartamento", IDDepartamento);
                    command.Parameters.AddWithValue("@IDRol", IDRol);
                    command.CommandType = CommandType.Text;
                    return command.ExecuteNonQuery();
                }
            }
        }

        public int cambiarContra(int IDLogIn, string Contrasena)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "UPDATE LogIns SET Contrasena = @Contrasena WHERE IDLogIn = @IDLogIn";
                    command.Parameters.AddWithValue("@Contrasena", Contrasena);
                    command.Parameters.AddWithValue("@IDLogIn", IDLogIn);
                    command.CommandType = CommandType.Text;
                    return command.ExecuteNonQuery();
                }
            }
        }



        public int Backup(string location)
        {
            using(var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "exec stpBackUpDataBase @location";
                    command.Parameters.AddWithValue("@location", location);
                    command.CommandType = CommandType.Text;
                    return command.ExecuteNonQuery();
                }
            }
        }

        public DataTable verUsuario()
        {
            using(var connection = GetConnection())
            {
                connection.Open();
                DataTable dt = new DataTable();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "SELECT IDUsuario, Nombre, (Apellido1 + ' ' + Apellido2) as Apellidos, Telefono, Celular, (Calle + ' ' + NumeroCasa) as Direccion, Ciudad, CodigoPostal " +
                        "FROM Usuario U left join CodigoPostal C on u.IDcodigoPostal = c.IDCodigoPostal";
                    SqlDataReader leer = command.ExecuteReader();
                    dt.Load(leer);
                    return dt;
                }
            }
        }

        public DataTable verUsuarioBuscar(string Nombre, string Apellido1)
        {

            using (var connection = GetConnection())
            {
                connection.Open();
                DataTable dt = new DataTable();
                using (var command = new SqlCommand())
                {

                    command.Connection = connection;
                    command.CommandText = "SELECT IDUsuario, Nombre, (Apellido1 + ' ' + Apellido2) as Apellidos, Telefono, Celular, (Calle + ' ' + NumeroCasa) as Direccion, Ciudad, CodigoPostal " +
                        "FROM Usuario U left join CodigoPostal C on u.IDcodigoPostal = c.IDCodigoPostal WHERE (@Nombre IS NULL OR U.Nombre = @Nombre) " +
                        "AND (@Apellido1 IS NULL OR U.Apellido1 = @Apellido1) ";
                    command.Parameters.AddWithValue("@Nombre", string.IsNullOrWhiteSpace(Nombre) ? (object)DBNull.Value : Nombre);
                    command.Parameters.AddWithValue("@Apellido1", string.IsNullOrWhiteSpace(Apellido1) ? (object)DBNull.Value : Apellido1);
                    SqlDataReader leer = command.ExecuteReader();
                    dt.Load(leer);
                    return dt;
                    
                }
            }
        }

        public int agregarUsuario(string Nombre, string Apellido1, string Apellido2, string Telefono, string Celular, string Calle, string NumeroCasa, int IDcodigoPostal)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO Usuario (Nombre, Apellido1, Apellido2, Telefono, Celular, Calle, NumeroCasa, IDcodigoPostal) " +
                        "VALUES (@Nombre, @Apellido1, @Apellido2, @Telefono, @Celular, @Calle, @NumeroCasa, @IDcodigoPostal)";
                    command.Parameters.AddWithValue("@Nombre", Nombre);
                    command.Parameters.AddWithValue("@Apellido1", Apellido1);
                    command.Parameters.AddWithValue("@Apellido2", Apellido2);
                    command.Parameters.AddWithValue("@Telefono", Telefono);
                    command.Parameters.AddWithValue("@Celular", Celular);
                    command.Parameters.AddWithValue("@Calle", Calle);
                    command.Parameters.AddWithValue("@NumeroCasa", NumeroCasa);
                    command.Parameters.AddWithValue("@IDcodigoPostal", IDcodigoPostal);
                    command.CommandType = CommandType.Text;
                    return command.ExecuteNonQuery();
                }
            }
        }
    
        public int modificarUsuario(string Nombre, string Apellido1, string Apellido2, string Calle, string NumeroCasa, int IDUsuario)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "UPDATE Usuario SET " +
                        "Nombre = COALESCE(@NuevoNombre, Nombre)" +
                        ",Apellido1 = COALESCE(@NuevoApellido1, Apellido1)" +
                        ",Apellido2 = COALESCE(@NuevoApellido2, Apellido2)," +
                        "Calle = COALESCE(@NuevaCalle, Calle)" +
                        ",NumeroCasa = COALESCE(@NuevoNumeroCasa, NumeroCasa)" +
                        "WHERE IDUsuario = @IDUsuario";
                    command.Parameters.AddWithValue("@NuevoNombre", string.IsNullOrWhiteSpace(Nombre) ? (object)DBNull.Value : Nombre);
                    command.Parameters.AddWithValue("@NuevoApellido1", string.IsNullOrWhiteSpace(Apellido1) ? (object)DBNull.Value : Apellido1);
                    command.Parameters.AddWithValue("@NuevoApellido2", string.IsNullOrWhiteSpace(Apellido2) ? (object)DBNull.Value : Apellido2);
                    command.Parameters.AddWithValue("@NuevaCalle", string.IsNullOrWhiteSpace(Calle) ? (object)DBNull.Value : Calle);
                    command.Parameters.AddWithValue("@NuevoNumeroCasa", string.IsNullOrWhiteSpace(NumeroCasa) ? (object)DBNull.Value : NumeroCasa);
                    command.Parameters.AddWithValue("@IDUsuario", IDUsuario);
                    command.CommandType = CommandType.Text;
                    return command.ExecuteNonQuery();
                    
                }
            }
        }

        public DataTable verTarifas()
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                DataTable dt = new DataTable();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "SELECT IDTarifa, tarifaPorMetroCubico,fechaInicio,FechaFinal FROM Tarifa WHERE FechaFinal IS NULL";
                    SqlDataReader leer = command.ExecuteReader();
                    dt.Load(leer);
                    return dt;
                }
            }
        }

        public DataTable verTarifasCompleta()
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                DataTable dt = new DataTable();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "SELECT IDTarifa, tarifaPorMetroCubico,fechaInicio,FechaFinal FROM Tarifa";
                    SqlDataReader leer = command.ExecuteReader();
                    dt.Load(leer);
                    return dt;
                }
            }
        }

        public int agregarTarifa(decimal Tarifa) { 
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO Tarifa (tarifaPorMetroCubico, fechaInicio) VALUES (@Tarifa, GETDATE())";
                    command.Parameters.AddWithValue("@Tarifa", Tarifa);
                    command.CommandType = CommandType.Text;
                    return command.ExecuteNonQuery();
                }
            }
        }

        public int desactivarTarifa(int IDTarifa)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "UPDATE Tarifa SET FechaFinal = GETDATE() WHERE IDTarifa = @IDTarifa";
                    command.Parameters.AddWithValue("@IDTarifa", IDTarifa);
                    command.CommandType = CommandType.Text;
                    return command.ExecuteNonQuery();
                }
            }
        }

        public int activarTarifa(int IDTarifa)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "UPDATE Tarifa SET fechaInicio = GETDATE(), FechaFinal = NULL WHERE IDTarifa = @IDTarifa";
                    command.Parameters.AddWithValue("@IDTarifa", IDTarifa);
                    command.CommandType = CommandType.Text;
                    return command.ExecuteNonQuery();
                }
            }
        }

        public DataTable verHistorialFactura()
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                DataTable dt = new DataTable();
                using(var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "SELECT fh.IDFactura,u.Nombre,u.Apellido1,u.Apellido2,zc.CodigoPostal,u.Calle,u.NumeroCasa,zc.Ciudad," +
                        "ep.Descripcion,t.tarifaPorMetroCubico,l.MetrosCubicos,p.Monto,p.FechaPago,fh.FechaEmision " +
                        "FROM FacturaHistorial fh LEFT JOIN EstadoPago ep ON fh.IDEstadoPago = ep.IDEstadoPago LEFT JOIN " +
                        "Usuario u ON fh.IDUsuario = u.IDUsuario LEFT JOIN Pago p ON fh.IDPago = p.IDPago LEFT JOIN Tarifa t ON p.IDTarifa = t.IDTarifa " +
                        "LEFT JOIN Lectura l ON p.IDLectura = l.IDLectura LEFT JOIN CodigoPostal zc ON u.IDCodigoPostal = zc.IDCodigoPostal";
                    SqlDataReader leer = command.ExecuteReader();
                    dt.Load(leer);
                    return dt;
                }
            }
        }
        
        public DataTable verHistorialFacturaBusqueda(string Nombre, string Apellido1, string Apellido2, string Descripcion, decimal? MontoMin, decimal? MontoMax)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                DataTable dt = new DataTable();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "SELECT fh.IDFactura, u.Nombre, u.Apellido1, u.Apellido2, zc.CodigoPostal, u.Calle, u.NumeroCasa, zc.Ciudad, " +
                        "ep.Descripcion, t.tarifaPorMetroCubico, l.MetrosCubicos, p.Monto, p.FechaPago, fh.FechaEmision " +
                        "FROM FacturaHistorial fh " +
                        "LEFT JOIN EstadoPago ep ON fh.IDEstadoPago = ep.IDEstadoPago " +
                        "LEFT JOIN Usuario u ON fh.IDUsuario = u.IDUsuario " +
                        "LEFT JOIN Pago p ON fh.IDPago = p.IDPago " +
                        "LEFT JOIN Tarifa t ON p.IDTarifa = t.IDTarifa " +
                        "LEFT JOIN Lectura l ON p.IDLectura = l.IDLectura " +
                        "LEFT JOIN CodigoPostal zc ON u.IDCodigoPostal = zc.IDCodigoPostal " +
                        "WHERE " +
                        "(u.Nombre LIKE '%' + @Nombre + '%' OR @Nombre IS NULL) " +
                        "AND (u.Apellido1 LIKE '%' + @Apellido1 + '%' OR @Apellido1 IS NULL) " +
                        "AND (u.Apellido2 LIKE '%' + @Apellido2 + '%' OR @Apellido2 IS NULL) " +
                        "AND (ep.Descripcion LIKE '%' + @Descripcion + '%' OR @Descripcion IS NULL) " +
                        "AND (p.Monto BETWEEN @MontoMin AND @MontoMax OR (@MontoMin IS NULL AND @MontoMax IS NULL)) ";

                    // Agregar parámetros con validación nula
                    command.Parameters.AddWithValue("@Nombre", string.IsNullOrWhiteSpace(Nombre) ? (object)DBNull.Value : Nombre);
                    command.Parameters.AddWithValue("@Apellido1", string.IsNullOrWhiteSpace(Apellido1) ? (object)DBNull.Value : Apellido1);
                    command.Parameters.AddWithValue("@Apellido2", string.IsNullOrWhiteSpace(Apellido2) ? (object)DBNull.Value : Apellido2);
                    command.Parameters.AddWithValue("@Descripcion", string.IsNullOrWhiteSpace(Descripcion) ? (object)DBNull.Value : Descripcion);
                    command.Parameters.AddWithValue("@MontoMin", MontoMin.HasValue ? (object)MontoMin.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@MontoMax", MontoMax.HasValue ? (object)MontoMax.Value : DBNull.Value);


                    SqlDataReader leer = command.ExecuteReader();
                    dt.Load(leer);
                    return dt;
                }
            }
        }

        public DataTable verUsuarioLectura()
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                DataTable dt = new DataTable();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "select u.IDUsuario, u.Nombre, (u.Apellido1+ ' ' +u.Apellido2) as Apellidos, " +
                        "(u.Calle+' ' +u.NumeroCasa+', '+ zc.Ciudad+', '+ zc.Estado+', '+ CAST(zc.CodigoPostal AS VARCHAR(10))) as Direccion " +
                        ",l.IDLectura, l.MetrosCubicos, l.FechaLectura from Lectura l left join Usuario u " +
                        "on l.IDUsuario = u.IDUsuario left join CodigoPostal zc on zc.IDcodigoPostal = u.IDcodigoPostal WHERE " +
                        "MONTH(l.FechaLectura) = MONTH(GETDATE()) AND YEAR(l.FechaLectura) = YEAR(GETDATE())";
                    SqlDataReader leer = command.ExecuteReader();
                    dt.Load(leer);
                    return dt;
                }
            }
        }

        public DataSet Tarifacb()


        {
            using (var connection = GetConnection())
            {
                connection.Open();
                DataSet ds = new DataSet();

                using (var command = new SqlCommand("SELECT IDTarifa, tarifaPorMetroCubico FROM Tarifa WHERE FechaFinal IS NULL", connection))
                {
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(ds);
                    }
                }

                return ds;
            }
        }


        public int crearPago(int IDLectura, decimal Monto, int IDTarifa)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO Pago (IDLectura,Monto,FechaPago,IDEstadoPago,IDTarifa) VALUES " +
                        "(@IDLectura,@Monto,GETDATE(),2,@IDTarifa)";
                    command.Parameters.AddWithValue("@IDLectura", IDLectura);
                    command.Parameters.AddWithValue("@Monto", Monto);
                    command.Parameters.AddWithValue("@IDTarifa", IDTarifa);
                    command.CommandType = CommandType.Text;
                    return command.ExecuteNonQuery();
                }
            }
        }

    }
}
