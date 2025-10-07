using System;
using System.Windows.Forms;
using Diez.DIEZ;

namespace Diez
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(new Form1());
        }
    }
}