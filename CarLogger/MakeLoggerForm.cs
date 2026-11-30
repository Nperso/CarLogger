using System;
using System.Windows.Forms;

namespace CarLogger
{
    public partial class MakeLoggerForm : Form
    {
        private readonly ILogger _logger;
        private readonly IDateTimeGenerator _dateTimeGenerator;

        public MakeLoggerForm(
            ILogger logger,
            IDateTimeGenerator dateTimeGenerator)
        {
            InitializeComponent();

            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;

            Text = "Make Logger";
        }

        private void btnFord_Click(object sender, EventArgs e)
        {
            _logger.LogMessage(
                "Make button Ford was pressed",
                _dateTimeGenerator);
        }

        private void btnChevy_Click(object sender, EventArgs e)
        {
            _logger.LogMessage(
                "Make button Chevy was pressed",
                _dateTimeGenerator);
        }

        private void btnToyota_Click(object sender, EventArgs e)
        {
            _logger.LogMessage(
                "Make button Toyota was pressed",
                _dateTimeGenerator);
        }
    }
}