namespace CarLogger
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnMake = new System.Windows.Forms.Button();
            this.btnModel = new System.Windows.Forms.Button();
            this.btnYear = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // btnMake
            this.btnMake.Location = new System.Drawing.Point(42, 389);
            this.btnMake.Name = "btnMake";
            this.btnMake.Size = new System.Drawing.Size(75, 23);
            this.btnMake.TabIndex = 0;
            this.btnMake.Text = "Make";
            this.btnMake.UseVisualStyleBackColor = true;
            this.btnMake.Click += new System.EventHandler(this.btnMake_Click);

            // btnModel
            this.btnModel.Location = new System.Drawing.Point(167, 389);
            this.btnModel.Name = "btnModel";
            this.btnModel.Size = new System.Drawing.Size(75, 23);
            this.btnModel.TabIndex = 1;
            this.btnModel.Text = "Model";
            this.btnModel.UseVisualStyleBackColor = true;
            this.btnModel.Click += new System.EventHandler(this.btnModel_Click);

            // btnYear
            this.btnYear.Location = new System.Drawing.Point(301, 389);
            this.btnYear.Name = "btnYear";
            this.btnYear.Size = new System.Drawing.Size(75, 23);
            this.btnYear.TabIndex = 2;
            this.btnYear.Text = "Year";
            this.btnYear.UseVisualStyleBackColor = true;
            this.btnYear.Click += new System.EventHandler(this.btnYear_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnYear);
            this.Controls.Add(this.btnModel);
            this.Controls.Add(this.btnMake);
            this.Name = "Form1";
            this.Text = "Car Logger";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnMake;
        private System.Windows.Forms.Button btnModel;
        private System.Windows.Forms.Button btnYear;
    }
}