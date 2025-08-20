using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CP;

namespace WindowsFormsApp1.CD
{
    internal class Login
    {
        string sqlconect = "server=localhost; database=parcial; integrated security = true";

        //Empleado
        public string emailEmp { get; set; }    //mail
        public int dniEmp { get; set; }         //DNI

        //Cliente
        public string emailCli { get; set; }    //mail
        public int dniCli { get; set; }         //DNI

        public void logEmp (Login log)
        {
            SqlConnection Conexion = new SqlConnection(sqlconect);
            bool loginSuccess = false;

            try
            {
                Conexion.Open();

                //Busqueda de usuario registrado.
                string cadena = "SELECT COUNT(*) FROM empleados WHERE mail = '" + log.emailEmp + "' AND dni = '" + log.dniEmp + "'";

                //COUNT(*) cuenta TODAS las filas del SQL

                SqlCommand comando = new SqlCommand(cadena, Conexion);
                comando.ExecuteNonQuery();

                int count = (int)comando.ExecuteScalar();

                if (count > 0) //Si es mayor a 0, entonces encontro un usuario. Pues el "0" es que no hay usuarios
                {
                    loginSuccess = true; // El login fue exitoso
                    MessageBox.Show("Inicio de sesion realizado exitosamente.");
                    Form call = new Interfaz_Empleado();
                    call.Show();
                }
                else
                {
                    MessageBox.Show("Email o DNI incorrectos.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                Conexion.Close();
            }
           
        }

        public void logCli(Login log)
        {
            SqlConnection Conexion = new SqlConnection(sqlconect);
            bool loginSuccess = false;

            try
            {
                Conexion.Open();

                //Busqueda de usuario registrado.
                string cadena = "SELECT COUNT(*) FROM clientes WHERE mail = '" + log.emailCli + "' AND dni = '" + log.dniCli + "'";

                //COUNT(*) cuenta TODAS las filas del SQL

                SqlCommand comando = new SqlCommand(cadena, Conexion);
                comando.ExecuteNonQuery();

                int count = (int)comando.ExecuteScalar();

                if (count > 0) //Si es mayor a 0, entonces encontro un usuario. Pues el "0" es que no hay usuarios
                {
                    loginSuccess = true; // El login fue exitoso
                    MessageBox.Show("Inicio de sesion realizado exitosamente.");
                    Form call = new Interfaz_Cliente();
                    call.Show();
                }
                else
                {
                    MessageBox.Show("Email o DNI incorrectos.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                Conexion.Close();
            }

        }

    }
}
