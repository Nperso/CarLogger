using System;
using System.Windows.Forms;

namespace CarLogger
{
    public partial class YearLoggerForm : Form
    {
        private readonly ILogger _logger;
        private readonly IDateTimeGenerator _dateTimeGenerator;

        public YearLoggerForm(
            ILogger logger,
            IDateTimeGenerator dateTimeGenerator)
        {
            InitializeComponent();

            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;

            Text = "Year Logger";
        }

        private void btn2022_Click(object sender, EventArgs e)
        {
            _logger.LogMessage(
                "Year button 2022 was pressed",
                _dateTimeGenerator);
        }

        private void btn2023_Click(object sender, EventArgs e)
        {
            _logger.LogMessage(
                "Year button 2023 was pressed",
                _dateTimeGenerator);
        }

        private void btn2024_Click(object sender, EventArgs e)
        {
            _logger.LogMessage(
                "Year button 2024 was pressed",
                _dateTimeGenerator);
        }
    }
}