using System.Windows.Forms;

namespace CarLogger
{
    public class MessageBoxLogger : ILogger
    {
        public void LogMessage(string message, IDateTimeGenerator dt)
        {
            MessageBox.Show(
                $"{message} at {dt.GetLogDateTime()}");
        }
    }
}