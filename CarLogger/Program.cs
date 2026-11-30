using System;
using System.Windows.Forms;

namespace CarLogger
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ILogger logger = new MessageBoxLogger();

            IDateTimeGenerator dateTimeGenerator =
                new NowDateTimeGenerator();

            Application.Run(
                new Form1(
                    logger,
                    dateTimeGenerator));
        }
    }
}