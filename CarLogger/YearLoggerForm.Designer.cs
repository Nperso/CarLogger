namespace CarLogger
{
    partial class YearLoggerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn2022 = new System.Windows.Forms.Button();
            this.btn2023 = new System.Windows.Forms.Button();
            this.btn2024 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn2022
            // 
            this.btn2022.Location = new System.Drawing.Point(49, 388);
            this.btn2022.Name = "btn2022";
            this.btn2022.Size = new System.Drawing.Size(75, 23);
            this.btn2022.TabIndex = 0;
            this.btn2022.Text = "2022";
            this.btn2022.UseVisualStyleBackColor = true;
            this.btn2022.Click += new System.EventHandler(this.btn2022_Click);
            // 
            // btn2023
            // 
            this.btn2023.Location = new System.Drawing.Point(196, 388);
            this.btn2023.Name = "btn2023";
            this.btn2023.Size = new System.Drawing.Size(75, 23);
            this.btn2023.TabIndex = 1;
            this.btn2023.Text = "2023";
            this.btn2023.UseVisualStyleBackColor = true;
            this.btn2023.Click += new System.EventHandler(this.btn2023_Click);
            // 
            // btn2024
            // 
            this.btn2024.Location = new System.Drawing.Point(342, 388);
            this.btn2024.Name = "btn2024";
            this.btn2024.Size = new System.Drawing.Size(75, 23);
            this.btn2024.TabIndex = 2;
            this.btn2024.Text = "2024";
            this.btn2024.UseVisualStyleBackColor = true;
            this.btn2024.Click += new System.EventHandler(this.btn2024_Click);
            // 
            // YearLoggerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn2024);
            this.Controls.Add(this.btn2023);
            this.Controls.Add(this.btn2022);
            this.Name = "YearLoggerForm";
            this.Text = "Year Lgger";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn2022;
        private System.Windows.Forms.Button btn2023;
        private System.Windows.Forms.Button btn2024;
    }
}