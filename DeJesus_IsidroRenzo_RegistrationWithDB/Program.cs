using System;
using System.Windows.Forms;

namespace DeJesus_IsidroRenzo_RegistrationWithDB
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmClubRegistration());
        }
    }
}
