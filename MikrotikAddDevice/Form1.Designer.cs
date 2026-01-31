namespace MikrotikAddDevice
{
    partial class Form1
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
            this.btnAddFirewall = new System.Windows.Forms.Button();
            this.logText = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnAddFirewall
            // 
            this.btnAddFirewall.Location = new System.Drawing.Point(83, 78);
            this.btnAddFirewall.Name = "btnAddFirewall";
            this.btnAddFirewall.Size = new System.Drawing.Size(78, 40);
            this.btnAddFirewall.TabIndex = 0;
            this.btnAddFirewall.Text = "button1";
            this.btnAddFirewall.UseVisualStyleBackColor = true;
            this.btnAddFirewall.Click += new System.EventHandler(this.btnAddFirewall_Click_1);
            // 
            // logText
            // 
            this.logText.AutoSize = true;
            this.logText.Location = new System.Drawing.Point(12, 214);
            this.logText.Name = "logText";
            this.logText.Size = new System.Drawing.Size(42, 13);
            this.logText.TabIndex = 1;
            this.logText.Text = "logText";
            this.logText.Click += new System.EventHandler(this.logText_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Controls.Add(this.logText);
            this.Controls.Add(this.btnAddFirewall);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAddFirewall;
        private System.Windows.Forms.Label logText;
    }
}

