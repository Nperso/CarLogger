using System;
using System.Windows.Forms;

namespace CarLogger
{
    public partial class ModelLoggerForm : Form
    {
        private readonly ILogger _logger;
        private readonly IDateTimeGenerator _dateTimeGenerator;

        public ModelLoggerForm(
            ILogger logger,
            IDateTimeGenerator dateTimeGenerator)
        {
            InitializeComponent();

            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;

            Text = "Model Logger";
        }

        private void btnCamry_Click(object sender, EventArgs e)
        {
            _logger.LogMessage(
                "Model button Camry was pressed",
                _dateTimeGenerator);
        }

        private void btnMustang_Click(object sender, EventArgs e)
        {
            _logger.LogMessage(
                "Model button Mustang was pressed",
                _dateTimeGenerator);
        }

        private void btnSilverado_Click(object sender, EventArgs e)
        {
            _logger.LogMessage(
                "Model button Silverado was pressed",
                _dateTimeGenerator);
        }
    }
}