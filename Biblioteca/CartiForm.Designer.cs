namespace Biblioteca
{
    partial class CartiForm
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
            this.lstCarti = new System.Windows.Forms.ListBox();
            this.btnAfiseaza = new System.Windows.Forms.Button();
            this.lblStare = new System.Windows.Forms.Label();
            this.txtDetalii = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lstCarti
            // 
            this.lstCarti.FormattingEnabled = true;
            this.lstCarti.Location = new System.Drawing.Point(199, 1);
            this.lstCarti.Name = "lstCarti";
            this.lstCarti.Size = new System.Drawing.Size(587, 160);
            this.lstCarti.TabIndex = 0;
            this.lstCarti.SelectedIndexChanged += new System.EventHandler(this.lstCarti_SelectedIndexChanged);
            // 
            // btnAfiseaza
            // 
            this.btnAfiseaza.Location = new System.Drawing.Point(-2, 354);
            this.btnAfiseaza.Name = "btnAfiseaza";
            this.btnAfiseaza.Size = new System.Drawing.Size(195, 96);
            this.btnAfiseaza.TabIndex = 1;
            this.btnAfiseaza.Text = "Afiseaza lista";
            this.btnAfiseaza.UseVisualStyleBackColor = true;
            this.btnAfiseaza.Click += new System.EventHandler(this.btnAfiseaza_Click);
            // 
            // lblStare
            // 
            this.lblStare.AutoSize = true;
            this.lblStare.Location = new System.Drawing.Point(466, 50);
            this.lblStare.Name = "lblStare";
            this.lblStare.Size = new System.Drawing.Size(0, 13);
            this.lblStare.TabIndex = 2;
            // 
            // txtDetalii
            // 
            this.txtDetalii.Location = new System.Drawing.Point(12, 12);
            this.txtDetalii.Multiline = true;
            this.txtDetalii.Name = "txtDetalii";
            this.txtDetalii.ReadOnly = true;
            this.txtDetalii.Size = new System.Drawing.Size(181, 149);
            this.txtDetalii.TabIndex = 3;
            this.txtDetalii.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // CartiForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtDetalii);
            this.Controls.Add(this.lblStare);
            this.Controls.Add(this.btnAfiseaza);
            this.Controls.Add(this.lstCarti);
            this.Name = "CartiForm";
            this.Text = "CartiForm";
            this.Load += new System.EventHandler(this.CartiForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstCarti;
        private System.Windows.Forms.Button btnAfiseaza;
        private System.Windows.Forms.Label lblStare;
        private System.Windows.Forms.TextBox txtDetalii;
    }
}