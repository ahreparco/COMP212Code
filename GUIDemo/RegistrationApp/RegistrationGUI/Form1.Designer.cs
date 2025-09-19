namespace RegistrationGUI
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.cboResidency = new System.Windows.Forms.ComboBox();
            this.lstCourses = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbtnPT = new System.Windows.Forms.RadioButton();
            this.rbtnFT = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbtnSETn = new System.Windows.Forms.RadioButton();
            this.rbtnSETy = new System.Windows.Forms.RadioButton();
            this.rbtnAL = new System.Windows.Forms.RadioButton();
            this.rbtnHI = new System.Windows.Forms.RadioButton();
            this.rbtnGD = new System.Windows.Forms.RadioButton();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(45, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(45, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Residency";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(46, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Courses";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(133, 28);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(120, 29);
            this.txtName.TabIndex = 3;
            // 
            // cboResidency
            // 
            this.cboResidency.FormattingEnabled = true;
            this.cboResidency.Location = new System.Drawing.Point(132, 81);
            this.cboResidency.Name = "cboResidency";
            this.cboResidency.Size = new System.Drawing.Size(121, 26);
            this.cboResidency.TabIndex = 4;
            // 
            // lstCourses
            // 
            this.lstCourses.FormattingEnabled = true;
            this.lstCourses.ItemHeight = 18;
            this.lstCourses.Location = new System.Drawing.Point(133, 135);
            this.lstCourses.Name = "lstCourses";
            this.lstCourses.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstCourses.Size = new System.Drawing.Size(120, 94);
            this.lstCourses.TabIndex = 5;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbtnPT);
            this.groupBox1.Controls.Add(this.rbtnFT);
            this.groupBox1.Location = new System.Drawing.Point(49, 252);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(204, 82);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Fulltime/Partime";
            // 
            // rbtnPT
            // 
            this.rbtnPT.AutoSize = true;
            this.rbtnPT.Location = new System.Drawing.Point(114, 44);
            this.rbtnPT.Name = "rbtnPT";
            this.rbtnPT.Size = new System.Drawing.Size(52, 22);
            this.rbtnPT.TabIndex = 1;
            this.rbtnPT.TabStop = true;
            this.rbtnPT.Text = "PT";
            this.rbtnPT.UseVisualStyleBackColor = true;
            // 
            // rbtnFT
            // 
            this.rbtnFT.AutoSize = true;
            this.rbtnFT.Location = new System.Drawing.Point(23, 44);
            this.rbtnFT.Name = "rbtnFT";
            this.rbtnFT.Size = new System.Drawing.Size(52, 22);
            this.rbtnFT.TabIndex = 0;
            this.rbtnFT.TabStop = true;
            this.rbtnFT.Text = "FT";
            this.rbtnFT.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbtnSETn);
            this.groupBox2.Controls.Add(this.rbtnSETy);
            this.groupBox2.Controls.Add(this.rbtnAL);
            this.groupBox2.Controls.Add(this.rbtnHI);
            this.groupBox2.Controls.Add(this.rbtnGD);
            this.groupBox2.Location = new System.Drawing.Point(297, 31);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(123, 274);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Program";
            // 
            // rbtnSETn
            // 
            this.rbtnSETn.AutoSize = true;
            this.rbtnSETn.Location = new System.Drawing.Point(28, 221);
            this.rbtnSETn.Name = "rbtnSETn";
            this.rbtnSETn.Size = new System.Drawing.Size(70, 22);
            this.rbtnSETn.TabIndex = 4;
            this.rbtnSETn.TabStop = true;
            this.rbtnSETn.Text = "SETn";
            this.rbtnSETn.UseVisualStyleBackColor = true;
            this.rbtnSETn.UseWaitCursor = true;
            this.rbtnSETn.CheckedChanged += new System.EventHandler(this.ProgramRadioButton_Handler);
            // 
            // rbtnSETy
            // 
            this.rbtnSETy.AutoSize = true;
            this.rbtnSETy.Location = new System.Drawing.Point(28, 180);
            this.rbtnSETy.Name = "rbtnSETy";
            this.rbtnSETy.Size = new System.Drawing.Size(70, 22);
            this.rbtnSETy.TabIndex = 3;
            this.rbtnSETy.TabStop = true;
            this.rbtnSETy.Text = "SETy";
            this.rbtnSETy.UseVisualStyleBackColor = true;
            this.rbtnSETy.CheckedChanged += new System.EventHandler(this.ProgramRadioButton_Handler);
            // 
            // rbtnAL
            // 
            this.rbtnAL.AutoSize = true;
            this.rbtnAL.Location = new System.Drawing.Point(28, 138);
            this.rbtnAL.Name = "rbtnAL";
            this.rbtnAL.Size = new System.Drawing.Size(55, 22);
            this.rbtnAL.TabIndex = 2;
            this.rbtnAL.TabStop = true;
            this.rbtnAL.Text = "AL";
            this.rbtnAL.UseVisualStyleBackColor = true;
            this.rbtnAL.CheckedChanged += new System.EventHandler(this.ProgramRadioButton_Handler);
            // 
            // rbtnHI
            // 
            this.rbtnHI.AutoSize = true;
            this.rbtnHI.Location = new System.Drawing.Point(28, 95);
            this.rbtnHI.Name = "rbtnHI";
            this.rbtnHI.Size = new System.Drawing.Size(51, 22);
            this.rbtnHI.TabIndex = 1;
            this.rbtnHI.TabStop = true;
            this.rbtnHI.Text = "HI";
            this.rbtnHI.UseVisualStyleBackColor = true;
            this.rbtnHI.CheckedChanged += new System.EventHandler(this.ProgramRadioButton_Handler);
            // 
            // rbtnGD
            // 
            this.rbtnGD.AutoSize = true;
            this.rbtnGD.CausesValidation = false;
            this.rbtnGD.Location = new System.Drawing.Point(28, 53);
            this.rbtnGD.Name = "rbtnGD";
            this.rbtnGD.Size = new System.Drawing.Size(57, 22);
            this.rbtnGD.TabIndex = 0;
            this.rbtnGD.TabStop = true;
            this.rbtnGD.Text = "GD";
            this.rbtnGD.UseVisualStyleBackColor = true;
            this.rbtnGD.CheckedChanged += new System.EventHandler(this.ProgramRadioButton_Handler);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(49, 403);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(178, 403);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 9;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // picLogo
            // 
            this.picLogo.Location = new System.Drawing.Point(-3, -1);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(432, 453);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogo.TabIndex = 10;
            this.picLogo.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(430, 450);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lstCourses);
            this.Controls.Add(this.cboResidency);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.picLogo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cboResidency;
        private System.Windows.Forms.ListBox lstCourses;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbtnPT;
        private System.Windows.Forms.RadioButton rbtnFT;
        private System.Windows.Forms.RadioButton rbtnSETn;
        private System.Windows.Forms.RadioButton rbtnSETy;
        private System.Windows.Forms.RadioButton rbtnAL;
        private System.Windows.Forms.RadioButton rbtnHI;
        private System.Windows.Forms.RadioButton rbtnGD;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.PictureBox picLogo;
    }
}

