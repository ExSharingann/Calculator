using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace Calculator
{
    public partial class Form1 : Form
    {
        private string Input = "";
        private string firstOperand = "";
        private char Operator = '\0';
        private bool isNewInput = true;
        public Form1()
        {
            InitializeComponent();

            button1.Click += Button_Click;
            button2.Click += Button_Click;
            button3.Click += Button_Click;
            button4.Click += Button_Click;
            button5.Click += Button_Click;
            button6.Click += Button_Click;
            button7.Click += Button_Click;
            button8.Click += Button_Click;
            button9.Click += Button_Click;
            button10.Click += Button_Click;
            button17.Click += Button_Click;
            button14.Click += Button_Click;
            button16.Click += Button_Click;
            button15.Click += Button_Click;
            button13.Click += Button_Click;
            button12.Click += Button_Click;
            button18.Click += Button_Click;
            buttonClear.Click += ClearButton_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Button_Click(object sender, EventArgs e)
        {
            var button = sender as System.Windows.Forms.Button;
            string text = button.Text;

            if ("0123456789.".Contains(text))
            {
                if (isNewInput)
                {
                    Input = text;
                    isNewInput = false;
                }
                else
                {
                    if (!(text == "." && Input.Contains(".")))
                        Input += text;
                }
            }
            else
            {
                if (text == "<")
                {
                    if (Input.Length > 0)
                        Input = Input.Substring(0, Input.Length - 1);
                }
                else if (text == "%")
                {
                    if (Input != "")
                    {
                        double val = double.Parse(Input);
                        Input = (val / 100).ToString();
                    }
                }
                else if (text == "=")
                {
                    if (firstOperand != "" && Operator != '\0' && !isNewInput)
                    {
                        double a = double.Parse(firstOperand);
                        double b = double.Parse(Input);
                        double result = 0;

                        switch (Operator)
                        {
                            case '+': result = a + b; break;
                            case '-': result = a - b; break;
                            case '*': result = a * b; break;
                            case '/': result = b != 0 ? a / b : 0; break;
                        }

                        Input = result.ToString();
                        firstOperand = "";
                        Operator = '\0';
                        isNewInput = true;
                    }
                }
                else
                {
                    if (Input != "")
                    {
                        if (firstOperand == "")
                        {
                            firstOperand = Input;
                            Operator = text[0];
                            isNewInput = true;
                        }
                        else if (!isNewInput)
                        {
                            double a = double.Parse(firstOperand);
                            double b = double.Parse(Input);
                            double result = 0;

                            switch (Operator)
                            {
                                case '+': result = a + b; break;
                                case '-': result = a - b; break;
                                case '*': result = a * b; break;
                                case '/': result = b != 0 ? a / b : 0; break;
                            }

                            Input = result.ToString();
                            firstOperand = Input;
                            Operator = text[0];
                            isNewInput = true;
                        }
                    }
                }
            }

            textBox1.Text = Input == "" ? "0" : Input;
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            Input = "";
            firstOperand = "";
            Operator = '\0';
            isNewInput = true;
            textBox1.Text = "0";
        }
    }
}
