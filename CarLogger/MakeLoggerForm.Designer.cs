namespace CarLogger
{
    partial class MakeLoggerForm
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
            this.btnFord = new System.Windows.Forms.Button();
            this.btnChevy = new System.Windows.Forms.Button();
            this.btnToyota = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnFord
            // 
            this.btnFord.Location = new System.Drawing.Point(28, 394);
            this.btnFord.Name = "btnFord";
            this.btnFord.Size = new System.Drawing.Size(75, 23);
            this.btnFord.TabIndex = 0;
            this.btnFord.Text = "Ford";
            this.btnFord.UseVisualStyleBackColor = true;
            this.btnFord.Click += new System.EventHandler(this.btnFord_Click);
            // 
            // btnChevy
            // 
            this.btnChevy.Location = new System.Drawing.Point(165, 394);
            this.btnChevy.Name = "btnChevy";
            this.btnChevy.Size = new System.Drawing.Size(75, 23);
            this.btnChevy.TabIndex = 1;
            this.btnChevy.Text = "Chevy";
            this.btnChevy.UseVisualStyleBackColor = true;
            // 
            // btnToyota
            // 
            this.btnToyota.Location = new System.Drawing.Point(296, 394);
            this.btnToyota.Name = "btnToyota";
            this.btnToyota.Size = new System.Drawing.Size(75, 23);
            this.btnToyota.TabIndex = 2;
            this.btnToyota.Text = "Toyota";
            this.btnToyota.UseVisualStyleBackColor = true;
            // 
            // MakeLoggerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnToyota);
            this.Controls.Add(this.btnChevy);
            this.Controls.Add(this.btnFord);
            this.Name = "MakeLoggerForm";
            this.Text = "Make Logger";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnFord;
        private System.Windows.Forms.Button btnChevy;
        private System.Windows.Forms.Button btnToyota;
    }
}