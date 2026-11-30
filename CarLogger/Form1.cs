using System;
using System.Windows.Forms;

namespace CarLogger
{
    public partial class Form1 : Form
    {
        private readonly ILogger _logger;
        private readonly IDateTimeGenerator _dateTimeGenerator;

        public Form1(
            ILogger logger,
            IDateTimeGenerator dateTimeGenerator)
        {
            InitializeComponent();

            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;

            Text = "Car Logger";
        }

        private void btnMake_Click(object sender, EventArgs e)
        {
            new MakeLoggerForm(
                _logger,
                _dateTimeGenerator).ShowDialog();
        }

        private void btnModel_Click(object sender, EventArgs e)
        {
            new ModelLoggerForm(
                _logger,
                _dateTimeGenerator).ShowDialog();
        }

        private void btnYear_Click(object sender, EventArgs e)
        {
            new YearLoggerForm(
                _logger,
                _dateTimeGenerator).ShowDialog();
        }
    }
}