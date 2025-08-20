using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CD;

namespace WindowsFormsApp1.CL
{
    internal class reg_cli
    {
        private string nom_cli, regMail_cli, regMailConf_cli;
        private int DNI_cli;

        public string Nom_cli { get => nom_cli; set => nom_cli = value; }
        public string RegMail_cli { get => regMail_cli; set => regMail_cli = value; }
        public string RegMailConf_cli { get => regMailConf_cli; set => regMailConf_cli = value; }
        public int DNI_cli1 { get => DNI_cli; set => DNI_cli = value; }

        public void regCliDat(reg_cli regCli)
        {
            if (regCli.regMail_cli == regCli.regMailConf_cli)
            {
                Registro con = new Registro();
                con.nom_cli = regCli.nom_cli;
                con.mail_cli = regCli.regMail_cli;
                con.mailConf_cli = regCli.regMailConf_cli;
                con.dni_cli = regCli.DNI_cli;

                con.registro_cli(con);
            }
            else if (regCli.regMail_cli != regCli.regMailConf_cli)
            {
                MessageBox.Show("Los correos electronicos no coinciden");
            }
        }
    }
}
