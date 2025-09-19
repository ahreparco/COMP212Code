namespace DelegateDemoGUI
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
            this.lblPublisherCount = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSubscriberCount = new System.Windows.Forms.Label();
            this.btnCreatePublisher = new System.Windows.Forms.Button();
            this.btnCreateSubscriber = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(69, 122);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Number of publisher";
            // 
            // lblPublisherCount
            // 
            this.lblPublisherCount.AutoSize = true;
            this.lblPublisherCount.Location = new System.Drawing.Point(307, 122);
            this.lblPublisherCount.Name = "lblPublisherCount";
            this.lblPublisherCount.Size = new System.Drawing.Size(16, 18);
            this.lblPublisherCount.TabIndex = 1;
            this.lblPublisherCount.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(430, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(158, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Number of subscriber";
            // 
            // lblSubscriberCount
            // 
            this.lblSubscriberCount.AutoSize = true;
            this.lblSubscriberCount.Location = new System.Drawing.Point(673, 122);
            this.lblSubscriberCount.Name = "lblSubscriberCount";
            this.lblSubscriberCount.Size = new System.Drawing.Size(16, 18);
            this.lblSubscriberCount.TabIndex = 3;
            this.lblSubscriberCount.Text = "0";
            // 
            // btnCreatePublisher
            // 
            this.btnCreatePublisher.Location = new System.Drawing.Point(72, 159);
            this.btnCreatePublisher.Name = "btnCreatePublisher";
            this.btnCreatePublisher.Size = new System.Drawing.Size(285, 48);
            this.btnCreatePublisher.TabIndex = 4;
            this.btnCreatePublisher.Text = "Create Publisher";
            this.btnCreatePublisher.UseVisualStyleBackColor = true;
            this.btnCreatePublisher.Click += new System.EventHandler(this.btnCreatePublisher_Click);
            // 
            // btnCreateSubscriber
            // 
            this.btnCreateSubscriber.Location = new System.Drawing.Point(433, 159);
            this.btnCreateSubscriber.Name = "btnCreateSubscriber";
            this.btnCreateSubscriber.Size = new System.Drawing.Size(290, 48);
            this.btnCreateSubscriber.TabIndex = 5;
            this.btnCreateSubscriber.Text = "Create Subscriber";
            this.btnCreateSubscriber.UseVisualStyleBackColor = true;
            this.btnCreateSubscriber.Click += new System.EventHandler(this.btnCreateSubscriber_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(799, 319);
            this.Controls.Add(this.btnCreateSubscriber);
            this.Controls.Add(this.btnCreatePublisher);
            this.Controls.Add(this.lblSubscriberCount);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblPublisherCount);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form Main";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPublisherCount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSubscriberCount;
        private System.Windows.Forms.Button btnCreatePublisher;
        private System.Windows.Forms.Button btnCreateSubscriber;
    }
}

