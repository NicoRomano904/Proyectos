using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1.CD;

namespace WindowsFormsApp1.CL
{
    internal class login_cli
    {
        private string mail_cli;
        private int dni_cli;

        public string Mail_cli { get => mail_cli; set => mail_cli = value; }
        public int Dni_cli { get => dni_cli; set => dni_cli = value; }

        public void logCliDat(login_cli logCli)
        {
            Login log = new Login();
            log.emailCli = logCli.Mail_cli;
            log.dniCli = logCli.Dni_cli;

            log.logCli(log);
        }
    }
}
