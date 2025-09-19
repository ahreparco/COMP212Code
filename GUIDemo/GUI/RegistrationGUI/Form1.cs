using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistrationGUI
{
    public partial class Form1 : Form
    {
        string program;
        public Form1()
        {
            InitializeComponent();
            InitGUI();
        }
    void InitGUI()
        {
            //set the text in the textbox
            txtName.Text = "dingpeichen";
            //populate the combobox
            cboResidency.DataSource = "Progress Morningside Downsview Storyart Ashtonbee".Split();
            cboResidency.Text = "Progress";
            //populate the listbox
            lstCourses.DataSource = "COMP123 COMP301 COMP214 COMP225 COMP125".Split();
            lstCourses.Text = "COMP123";
            //set the image on the picturebox
            picLogo.ImageLocation = "images.jpeg";
            //check the FT radiobutton
            rbtnFT.Checked = true;
            //check the GD rediobutton
            rbtnGD.Checked = true;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string info = $"{txtName.Text} ({cboResidency.Text}) {Environment.NewLine}";
            info += $"{lstCourses.Text} ({(rbtnFT.Checked ? "FT" : "PT")}) {Environment.NewLine}";
            info += $"Courses: {Environment.NewLine}";
            foreach (string s in lstCourses.SelectedItems)
            {
                info += $" {s}{Environment.NewLine}" ;
            }

            MessageBox.Show(info, "Registration Info");
        }

        private void ProgramRadioButton_Handler(object sender, EventArgs e)
        {
            RadioButton button = sender as RadioButton;
            program = button.Text;
        }
    }
}
