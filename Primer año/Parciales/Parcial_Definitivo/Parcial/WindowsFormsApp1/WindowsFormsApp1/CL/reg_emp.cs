using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CD;

namespace WindowsFormsApp1.CL
{
    internal class reg_emp
    {
        private string nom_emp, regMail_emp, regMailConf_emp;
        private int DNI_emp;

        public string Nom_emp { get => nom_emp; set => nom_emp = value; }
        public string RegMail_emp { get => regMail_emp; set => regMail_emp = value; }
        public string RegMailConf_emp { get => regMailConf_emp; set => regMailConf_emp = value; }
        public int DNI_emp1 { get => DNI_emp; set => DNI_emp = value; }

        public void regEmpDat(reg_emp regEmp)
        {
            if (regEmp.regMail_emp == regEmp.regMailConf_emp)
            {
                Registro con = new Registro();
                con.nom_emp = regEmp.nom_emp;
                con.mail_emp = regEmp.regMail_emp;
                con.mailConf_emp = regEmp.regMailConf_emp;
                con.dni_emp = regEmp.DNI_emp;

                con.registro_emp(con);
            }
            else if (regEmp.regMail_emp != regEmp.regMailConf_emp)
            {
                MessageBox.Show("Los correos electronicos no coinciden");
            }
        }
    }
}
