using System;
using FractionLib;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FractionGUI
{
    public partial class Form1 : Form
    {
        string program;
        public Form1()
        {
            InitializeComponent();
            InitGui();
        }

        void InitGui()
        {
            txtFirstN.Text = "1";
            txtFirstD.Text = "3";
            txtSecondN.Text = "2";
            txtSecondD.Text = "3";
            rbtnadd.Checked = true;

        }
        private void DoCalculation()
        {
            Fraction fraction1 = new Fraction(txtFirstN.Text, txtFirstD.Text);
            Fraction fraction2 = new Fraction(txtSecondN.Text, txtSecondD.Text);
            Fraction result = new Fraction();

            GetSelectedRadioButtonText(gboxOperation);

            switch (program)
            {
                case "+":
                    result = fraction1 + fraction2;
                    break;
                case "-":
                    result = fraction1 - fraction2;
                    break;
                case "*":
                    result = fraction1 * fraction2;
                    break;
                case "/":
                    result = fraction1 / fraction2;
                    break;
                default:
                    MessageBox.Show("Please select an operation.", "Error");
                    break;
            }
            txtResultN.Text = result.Top.ToString();
            txtResultD.Text = result.Bottom.ToString();
        }

        private void btnPerformOperation_Click(object sender, EventArgs e)
        {
            DoCalculation();
        }
        private void OperationRadioButton_Handler(object sender, EventArgs e)
        {
            RadioButton button = sender as RadioButton;
            program = button.Text;
            DoCalculation();
        }
        private void GetSelectedRadioButtonText(GroupBox groupBox)
        {
            foreach (Control control in groupBox.Controls)
            {
                if (control is RadioButton radioButton && radioButton.Checked)
                {
                    program = radioButton.Text;
                    return;
                }
            }
        }
        private void TextChanged(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
                return;
            else
                e.Handled = true;
        }
    }
}
