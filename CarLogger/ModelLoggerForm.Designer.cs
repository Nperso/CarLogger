namespace CarLogger
{
    partial class ModelLoggerForm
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
            this.btnCamry = new System.Windows.Forms.Button();
            this.btnMustang = new System.Windows.Forms.Button();
            this.btnSilverado = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnCamry
            // 
            this.btnCamry.Location = new System.Drawing.Point(50, 393);
            this.btnCamry.Name = "btnCamry";
            this.btnCamry.Size = new System.Drawing.Size(75, 23);
            this.btnCamry.TabIndex = 0;
            this.btnCamry.Text = "Camry";
            this.btnCamry.UseVisualStyleBackColor = true;
            this.btnCamry.Click += new System.EventHandler(this.btnCamry_Click);
            // 
            // btnMustang
            // 
            this.btnMustang.Location = new System.Drawing.Point(211, 393);
            this.btnMustang.Name = "btnMustang";
            this.btnMustang.Size = new System.Drawing.Size(75, 23);
            this.btnMustang.TabIndex = 1;
            this.btnMustang.Text = "Mustang";
            this.btnMustang.UseVisualStyleBackColor = true;
            this.btnMustang.Click += new System.EventHandler(this.btnMustang_Click);
            // 
            // btnSilverado
            // 
            this.btnSilverado.Location = new System.Drawing.Point(385, 393);
            this.btnSilverado.Name = "btnSilverado";
            this.btnSilverado.Size = new System.Drawing.Size(75, 23);
            this.btnSilverado.TabIndex = 2;
            this.btnSilverado.Text = "Silverado";
            this.btnSilverado.UseVisualStyleBackColor = true;
            this.btnSilverado.Click += new System.EventHandler(this.btnSilverado_Click);
            // 
            // ModelLoggerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSilverado);
            this.Controls.Add(this.btnMustang);
            this.Controls.Add(this.btnCamry);
            this.Name = "ModelLoggerForm";
            this.Text = "Model Logger";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCamry;
        private System.Windows.Forms.Button btnMustang;
        private System.Windows.Forms.Button btnSilverado;
    }
}