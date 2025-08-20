using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1.CD;

namespace WindowsFormsApp1.CL
{
    internal class login_emp
    {
        private string mail_emp;
        private int dni_emp;

        public string Mail_emp { get => mail_emp; set => mail_emp = value; }
        public int Dni_emp { get => dni_emp; set => dni_emp = value; }

        public void logEmpDat(login_emp logEmp)
        {
            Login log = new Login();
            log.emailEmp = logEmp.Mail_emp;
            log.dniEmp = logEmp.Dni_emp;

            log.logEmp(log);
        }
    }
}
