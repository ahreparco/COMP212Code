namespace FractionGUI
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
            this.btnPerformOperation = new System.Windows.Forms.Button();
            this.txtResultD = new System.Windows.Forms.TextBox();
            this.txtResultN = new System.Windows.Forms.TextBox();
            this.txtSecondD = new System.Windows.Forms.TextBox();
            this.txtSecondN = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.gboxOperation = new System.Windows.Forms.GroupBox();
            this.rbtndivide = new System.Windows.Forms.RadioButton();
            this.rbtnmulti = new System.Windows.Forms.RadioButton();
            this.rbtnminus = new System.Windows.Forms.RadioButton();
            this.rbtnadd = new System.Windows.Forms.RadioButton();
            this.txtFirstD = new System.Windows.Forms.TextBox();
            this.txtFirstN = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gboxOperation.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnPerformOperation
            // 
            this.btnPerformOperation.Location = new System.Drawing.Point(225, 327);
            this.btnPerformOperation.Name = "btnPerformOperation";
            this.btnPerformOperation.Size = new System.Drawing.Size(362, 27);
            this.btnPerformOperation.TabIndex = 29;
            this.btnPerformOperation.Text = "Perform Operation";
            this.btnPerformOperation.UseVisualStyleBackColor = true;
            // 
            // txtResultD
            // 
            this.txtResultD.Location = new System.Drawing.Point(706, 147);
            this.txtResultD.Name = "txtResultD";
            this.txtResultD.ReadOnly = true;
            this.txtResultD.Size = new System.Drawing.Size(30, 29);
            this.txtResultD.TabIndex = 28;
            // 
            // txtResultN
            // 
            this.txtResultN.Location = new System.Drawing.Point(623, 146);
            this.txtResultN.Name = "txtResultN";
            this.txtResultN.ReadOnly = true;
            this.txtResultN.Size = new System.Drawing.Size(32, 29);
            this.txtResultN.TabIndex = 27;
            // 
            // txtSecondD
            // 
            this.txtSecondD.Location = new System.Drawing.Point(527, 147);
            this.txtSecondD.Name = "txtSecondD";
            this.txtSecondD.Size = new System.Drawing.Size(32, 29);
            this.txtSecondD.TabIndex = 26;
            // 
            // txtSecondN
            // 
            this.txtSecondN.Location = new System.Drawing.Point(451, 147);
            this.txtSecondN.Name = "txtSecondN";
            this.txtSecondN.Size = new System.Drawing.Size(30, 29);
            this.txtSecondN.TabIndex = 25;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(581, 150);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(18, 18);
            this.label7.TabIndex = 24;
            this.label7.Text = "=";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(678, 150);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(13, 18);
            this.label6.TabIndex = 23;
            this.label6.Text = "/";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(492, 150);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(13, 18);
            this.label5.TabIndex = 22;
            this.label5.Text = "/";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(629, 96);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 18);
            this.label4.TabIndex = 21;
            this.label4.Text = "Result";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(448, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 18);
            this.label3.TabIndex = 20;
            this.label3.Text = "Second";
            // 
            // gboxOperation
            // 
            this.gboxOperation.Controls.Add(this.rbtndivide);
            this.gboxOperation.Controls.Add(this.rbtnmulti);
            this.gboxOperation.Controls.Add(this.rbtnminus);
            this.gboxOperation.Controls.Add(this.rbtnadd);
            this.gboxOperation.Location = new System.Drawing.Point(225, 96);
            this.gboxOperation.Name = "gboxOperation";
            this.gboxOperation.Size = new System.Drawing.Size(182, 203);
            this.gboxOperation.TabIndex = 19;
            this.gboxOperation.TabStop = false;
            this.gboxOperation.Text = "Operation";
            // 
            // rbtndivide
            // 
            this.rbtndivide.AutoSize = true;
            this.rbtndivide.Location = new System.Drawing.Point(17, 168);
            this.rbtndivide.Name = "rbtndivide";
            this.rbtndivide.Size = new System.Drawing.Size(38, 22);
            this.rbtndivide.TabIndex = 3;
            this.rbtndivide.TabStop = true;
            this.rbtndivide.Text = "/";
            this.rbtndivide.UseVisualStyleBackColor = true;
            this.rbtndivide.CheckedChanged += new System.EventHandler(this.OperationRadioButton_Handler);
            // 
            // rbtnmulti
            // 
            this.rbtnmulti.AutoSize = true;
            this.rbtnmulti.Location = new System.Drawing.Point(17, 123);
            this.rbtnmulti.Name = "rbtnmulti";
            this.rbtnmulti.Size = new System.Drawing.Size(41, 22);
            this.rbtnmulti.TabIndex = 2;
            this.rbtnmulti.TabStop = true;
            this.rbtnmulti.Text = "*";
            this.rbtnmulti.UseVisualStyleBackColor = true;
            this.rbtnmulti.CheckedChanged += new System.EventHandler(this.OperationRadioButton_Handler);
            // 
            // rbtnminus
            // 
            this.rbtnminus.AutoSize = true;
            this.rbtnminus.Location = new System.Drawing.Point(17, 84);
            this.rbtnminus.Name = "rbtnminus";
            this.rbtnminus.Size = new System.Drawing.Size(39, 22);
            this.rbtnminus.TabIndex = 1;
            this.rbtnminus.TabStop = true;
            this.rbtnminus.Text = "-";
            this.rbtnminus.UseVisualStyleBackColor = true;
            this.rbtnminus.CheckedChanged += new System.EventHandler(this.OperationRadioButton_Handler);
            // 
            // rbtnadd
            // 
            this.rbtnadd.AutoSize = true;
            this.rbtnadd.Location = new System.Drawing.Point(17, 40);
            this.rbtnadd.Name = "rbtnadd";
            this.rbtnadd.Size = new System.Drawing.Size(41, 25);
            this.rbtnadd.TabIndex = 0;
            this.rbtnadd.TabStop = true;
            this.rbtnadd.Text = "+";
            this.rbtnadd.UseCompatibleTextRendering = true;
            this.rbtnadd.UseVisualStyleBackColor = true;
            this.rbtnadd.CheckedChanged += new System.EventHandler(this.OperationRadioButton_Handler);
            // 
            // txtFirstD
            // 
            this.txtFirstD.Location = new System.Drawing.Point(146, 147);
            this.txtFirstD.Name = "txtFirstD";
            this.txtFirstD.Size = new System.Drawing.Size(31, 29);
            this.txtFirstD.TabIndex = 18;
            // 
            // txtFirstN
            // 
            this.txtFirstN.Location = new System.Drawing.Point(67, 146);
            this.txtFirstN.Name = "txtFirstN";
            this.txtFirstN.Size = new System.Drawing.Size(31, 29);
            this.txtFirstN.TabIndex = 17;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(116, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(13, 18);
            this.label2.TabIndex = 16;
            this.label2.Text = "/";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(64, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 18);
            this.label1.TabIndex = 15;
            this.label1.Text = "First";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnPerformOperation);
            this.Controls.Add(this.txtResultD);
            this.Controls.Add(this.txtResultN);
            this.Controls.Add(this.txtSecondD);
            this.Controls.Add(this.txtSecondN);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.gboxOperation);
            this.Controls.Add(this.txtFirstD);
            this.Controls.Add(this.txtFirstN);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gboxOperation.ResumeLayout(false);
            this.gboxOperation.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnPerformOperation;
        private System.Windows.Forms.TextBox txtResultD;
        private System.Windows.Forms.TextBox txtResultN;
        private System.Windows.Forms.TextBox txtSecondD;
        private System.Windows.Forms.TextBox txtSecondN;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gboxOperation;
        private System.Windows.Forms.RadioButton rbtndivide;
        private System.Windows.Forms.RadioButton rbtnmulti;
        private System.Windows.Forms.RadioButton rbtnminus;
        private System.Windows.Forms.RadioButton rbtnadd;
        private System.Windows.Forms.TextBox txtFirstD;
        private System.Windows.Forms.TextBox txtFirstN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}

