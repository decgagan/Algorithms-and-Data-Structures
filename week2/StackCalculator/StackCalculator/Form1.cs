using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StackCalculator
{
    public partial class Form1 : Form
    {
        IntStack theStack = new IntStack(); 

        public Form1()
        {
            InitializeComponent();
        }



        private void btnEnter_Click(object sender, EventArgs e)
        {
            try
            {
                process(txtData.Text);
                txtTopStack.Text = theStack.IsEmpty() ? "" : theStack.Peek().ToString();
                txtStackDisplay.Text = theStack.Print();
                txtData.Clear();
                txtData.Focus();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Stack Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Enter a valid integer or operator (+, -, *, /, <>).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void process(string input)
        {
            int rhs, lhs;
            switch (input)
            {
                case "+":
                    theStack.Push(theStack.Pop() + theStack.Pop());
                    break;
                case "-":
                       rhs = theStack.Pop();
                       lhs = theStack.Pop();
                     theStack.Push(lhs - rhs);
                    break;
                // C7: Multiplication
                case "*":
                    theStack.Push(theStack.Pop() * theStack.Pop());
                    break;

                // C7: Division (pop rhs first, then lhs; guard against divide-by-zero)
                case "/":
                    rhs = theStack.Pop();
                    lhs = theStack.Pop();
                    if (rhs == 0)
                    {
                        throw new DivideByZeroException("Cannot divide by zero.");
                    }
                    theStack.Push(lhs / rhs);
                    break;

                // C8: Exchange top two elements
                case "<>":
                    theStack.Exchange();
                    break;
                default:
                    theStack.Push(Convert.ToInt32(input));
                    break;
            }
            
        }



    }
}