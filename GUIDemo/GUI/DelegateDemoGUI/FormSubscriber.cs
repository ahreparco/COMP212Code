using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DelegateDemoGUI
{
    public partial class FormSubscriber : Form
    {
        Form1 mainForm;
        public FormSubscriber(Form1 manager, string title)
        {
            InitializeComponent();
            this.Text = title;
            this.mainForm = manager;
        }
        public void MessageHandler(object sender, PublisherEventArgs e)
        {
            txtMessage.AppendText($"{e.Message}({e.Time.ToLongTimeString()}){Environment.NewLine}");
        }

        public void FormSubscriber_FormClosed(object sender, FormClosedEventArgs e)
        {
            mainForm.Subscriber_Closed(sender, e);
        }
    }
}
