using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1.CD
{
    internal class Registro
    {
        string sqlconect = "server=localhost; database=parcial; integrated security = true";

        //Empleados
        public string nom_emp { get; set; }         //Nombre
        public string mail_emp { get; set; }        //Mail
        public string mailConf_emp { get; set; }    //Confirmacion de Mail
        public int dni_emp { get; set; }            //dni 

        //Cliente
        public string nom_cli { get; set; }         //Nombre
        public string mail_cli { get; set; }        //Mail
        public string mailConf_cli { get; set; }    //Confirmacion de Mail
        public int dni_cli { get; set; }            //dni 

        //Registro de empleados
        public void registro_emp(Registro regEmp)
        {
            SqlConnection Conexion = new SqlConnection(sqlconect);

            //Otro metodo:
           // string cadena = "INSERT INTO empleados(nombre_completo, mail, dni) VALUES (@nombre_completo, @mail, @dni)";

            string cadena = "INSERT INTO empleados(nombre_completo, mail, dni) VALUES('" + regEmp.nom_emp + "','" + regEmp.mail_emp + "','" + regEmp.dni_emp + "')";
             
            Conexion.Open();

            SqlCommand comando = new SqlCommand(cadena, Conexion);
            /* Otro metodo:
            comando.Parameters.AddWithValue("@nombre_completo", regEmp.nom_emp);
            comando.Parameters.AddWithValue("@mail", regEmp.mail_emp);
            comando.Parameters.AddWithValue("@dni", regEmp.dni_emp); */

            comando.ExecuteNonQuery();

            MessageBox.Show("Los datos se guardaron correctamente");
            Conexion.Close();
        }

        //Registro de clientes
        public void registro_cli(Registro regCli)
        {
            SqlConnection Conexion = new SqlConnection(sqlconect);

            string cadena = "INSERT INTO clientes(nombre_completo, mail, dni) VALUES('" + regCli.nom_cli + "','" + regCli.mail_cli + "','" + regCli.dni_cli + "')";

            Conexion.Open();

            SqlCommand comando = new SqlCommand(cadena, Conexion);

            comando.ExecuteNonQuery();

            MessageBox.Show("Los datos se guardaron correctamente");
            Conexion.Close();
        }
    }
}
