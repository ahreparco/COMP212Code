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
    public partial class FormPublisher : Form
    {
        Form1 mainForm;
        public event PublisherHandler OnPublish;
        public FormPublisher(Form1 form1, string title)
        {
            InitializeComponent();
            this.Text = title;
            mainForm = form1;
        }

        private void btnPublish_Click(object sender, EventArgs e)
        {
            OnPublish?.Invoke(
                this, new PublisherEventArgs(txtMessage.Text, DateTime.Now));
        }
        public void FormPublisher_FormClosed(object sender, FormClosedEventArgs e)
        {
            mainForm.Publisher_Closed(sender, e);
        }
    }
}
