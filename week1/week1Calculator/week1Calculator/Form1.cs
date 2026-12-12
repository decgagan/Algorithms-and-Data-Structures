using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace week1Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num1 = Convert.ToInt32(txtNum1.Text);
            int num2 = Convert.ToInt32(txtNum2.Text);
            int result = 0;

            if (rdoAdd.Checked)
            {
                result = num1 + num2;
            }
            else if (rdoSub.Checked)
            {
                result = num1 - num2;
            }
            else if (rdoMul.Checked)
            {
                result = num1 * num2;
            }
            else if (rdoPow.Checked)
            {
                result = 1;
                for (int i = 0; i < num2; i++)
                {
                    result *= num1;
                }
            }

            txtResult.Text = result.ToString();
        }
    }
}
