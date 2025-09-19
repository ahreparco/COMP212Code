namespace PremierGUI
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
            this.txtName = new System.Windows.Forms.Label();
            this.picPremier = new System.Windows.Forms.PictureBox();
            this.txtDate = new System.Windows.Forms.Label();
            this.listPremier = new System.Windows.Forms.ListBox();
            this.txtConstituent = new System.Windows.Forms.Label();
            this.txtParty = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picPremier)).BeginInit();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.AutoSize = true;
            this.txtName.Location = new System.Drawing.Point(21, 30);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(50, 18);
            this.txtName.TabIndex = 0;
            this.txtName.Text = "label1";
            // 
            // picPremier
            // 
            this.picPremier.Location = new System.Drawing.Point(76, 80);
            this.picPremier.Name = "picPremier";
            this.picPremier.Size = new System.Drawing.Size(186, 208);
            this.picPremier.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picPremier.TabIndex = 1;
            this.picPremier.TabStop = false;
            // 
            // txtDate
            // 
            this.txtDate.AutoSize = true;
            this.txtDate.Location = new System.Drawing.Point(21, 321);
            this.txtDate.Name = "txtDate";
            this.txtDate.Size = new System.Drawing.Size(50, 18);
            this.txtDate.TabIndex = 2;
            this.txtDate.Text = "label2";
            // 
            // listPremier
            // 
            this.listPremier.FormattingEnabled = true;
            this.listPremier.ItemHeight = 18;
            this.listPremier.Location = new System.Drawing.Point(405, 30);
            this.listPremier.Name = "listPremier";
            this.listPremier.Size = new System.Drawing.Size(136, 292);
            this.listPremier.TabIndex = 3;
            this.listPremier.SelectedIndexChanged += new System.EventHandler(this.listPremier_SelectedIndexChanged);
            // 
            // txtConstituent
            // 
            this.txtConstituent.AutoSize = true;
            this.txtConstituent.Location = new System.Drawing.Point(21, 339);
            this.txtConstituent.Name = "txtConstituent";
            this.txtConstituent.Size = new System.Drawing.Size(50, 18);
            this.txtConstituent.TabIndex = 4;
            this.txtConstituent.Text = "label1";
            // 
            // txtParty
            // 
            this.txtParty.AutoSize = true;
            this.txtParty.Location = new System.Drawing.Point(21, 358);
            this.txtParty.Name = "txtParty";
            this.txtParty.Size = new System.Drawing.Size(50, 18);
            this.txtParty.TabIndex = 5;
            this.txtParty.Text = "label2";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(565, 450);
            this.Controls.Add(this.txtParty);
            this.Controls.Add(this.txtConstituent);
            this.Controls.Add(this.listPremier);
            this.Controls.Add(this.txtDate);
            this.Controls.Add(this.picPremier);
            this.Controls.Add(this.txtName);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.picPremier)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label txtName;
        private System.Windows.Forms.PictureBox picPremier;
        private System.Windows.Forms.Label txtDate;
        private System.Windows.Forms.ListBox listPremier;
        private System.Windows.Forms.Label txtConstituent;
        private System.Windows.Forms.Label txtParty;
    }
}

