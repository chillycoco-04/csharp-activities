using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AbrantesCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            inputBox.Text = "0";
        }
        bool isNewInput = false;
        private void AppendNumber(string num)
        {
            if (isNewInput)
            {
                if (inputBox.Text == "Math Error")
                {
                    inputBox.Text = num;
                }
                else
                {
                    if (inputBox.Text == "0")
                    {
                        inputBox.Text = "";
                        inputBox.Text += num;    
                    }
                    else
                    {
                        inputBox.Text += num;
                    }
                }
                inputBox.SelectionStart = inputBox.Text.Length;  // Move caret to end
                inputBox.SelectionLength = 0;
                isNewInput = false;
            }
            else if (num == ".")
            {
                if (!inputBox.Text.Contains("."))
                {
                    if (inputBox.Text.Length == 0)
                    {
                        inputBox.Text += ("0" + num);
                        inputBox.SelectionStart = inputBox.Text.Length;  // Move caret to end
                        inputBox.SelectionLength = 0;         // Make sure nothing is selected
                    }
                    else
                    {
                        inputBox.Text += num;
                        inputBox.SelectionStart = inputBox.Text.Length;  // Move caret to end
                        inputBox.SelectionLength = 0;         // Make sure nothing is selected
                    }
                }
            }
            else if (inputBox.Text == "0")
            {
                inputBox.Text = "";
                inputBox.Text += num;                 // Add the number to the textbox
                inputBox.SelectionStart = inputBox.Text.Length;  // Move caret to end
                inputBox.SelectionLength = 0;         // Make sure nothing is selected
                //inputBox.Focus();                     // Optional: keep focus on textbox
            }
            else
            {
                inputBox.Text += num;                 // Add the number to the textbox
                inputBox.SelectionStart = inputBox.Text.Length;  // Move caret to end
                inputBox.SelectionLength = 0;         // Make sure nothing is selected
                //inputBox.Focus();                     // Optional: keep focus on textbox
            }

        }
        List<string> Tokenize(string input)
        {
            List<string> tokens = new List<string>();
            string number = "";

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                // Detect negative number
                if (c == '-' && (i == 0 || "+-x÷%".Contains(input[i - 1])))
                {
                    number += c; // attach minus to number
                }
                else if (char.IsDigit(c) || c == '.')
                {
                    number += c;
                }
                else if ("+-x÷%".Contains(c))
                {
                    if (number != "")
                    {
                        tokens.Add(number);
                        number = "";
                    }
                    tokens.Add(c.ToString());
                }
            }

            if (number != "")
                tokens.Add(number);

            return tokens;
        }
        int Precedence(string op)
        {
            if (op == "+" || op == "-") return 1;
            if (op == "x" || op == "÷" || op == "%") return 2;
            return 0;
        }
        List<string> InfixToPostfix(List<string> tokens)
        {
            List<string> output = new List<string>();
            Stack<string> ops = new Stack<string>();

            foreach (var token in tokens)
            {
                if (double.TryParse(token, out _))
                {
                    output.Add(token);
                }
                else
                {
                    while (ops.Count > 0 &&
                           Precedence(ops.Peek()) >= Precedence(token))
                    {
                        output.Add(ops.Pop());
                    }
                    ops.Push(token);
                }
            }

            while (ops.Count > 0)
                output.Add(ops.Pop());

            return output;
        }
        double EvaluatePostfix(List<string> postfix)
        {
            Stack<double> stack = new Stack<double>();

            foreach (var token in postfix)
            {
                if (double.TryParse(token, out double num))
                {
                    stack.Push(num);
                }
                else
                {
                    double b = stack.Pop();
                    double a = stack.Pop();
                    double res = 0;

                    switch (token)
                    {
                        case "+":
                            res = a + b;
                            break;

                        case "-":
                            res = a - b;
                            break;

                        case "x":
                            res = a * b;
                            break;

                        case "÷":
                            if (b == 0)
                                throw new DivideByZeroException();
                            res = a / b;
                            break;

                        case "%":
                            if (b == 0)
                                throw new DivideByZeroException();
                            res = a % b;
                            break;
                    }

                    if (double.IsInfinity(res) || double.IsNaN(res))
                        throw new Exception("Math Error");

                    stack.Push(res);
                }
            }

            return stack.Pop();
        }

        private void Backspace()
        {
            inputBox.SelectionStart = inputBox.TextLength;
            int pos = inputBox.SelectionStart;  // Current caret position
            if (pos > 1)
            {
                // Remove character to the left of caret
                inputBox.Text = inputBox.Text.Remove(pos - 1, 1);

                // Move caret left
                inputBox.SelectionStart = pos - 1;
                inputBox.SelectionLength = 0;
            }
            else if (pos == 1)
            {
                inputBox.Text = "0";
            }

            inputBox.Focus();  // Keep focus on the textbox
        }

        private void button19_Click(object sender, EventArgs e)
        {
            inputBox.Text = "0";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            hisListBox.Items.Clear();
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hisListBox.SelectedItem != null)
            {
                string selected = hisListBox.SelectedItem.ToString();

                // Extract result after "="
                string[] parts = selected.Split('=');
                string result = parts[1].Trim();

                inputBox.Text = result;
                isNewInput = true;
            }
        }

        private void butt7_Click(object sender, EventArgs e)
        {
            AppendNumber(butt7.Text);
        }

        private void butt8_Click(object sender, EventArgs e)
        {
            AppendNumber(butt8.Text);
        }

        private void butt9_Click(object sender, EventArgs e)
        {
            AppendNumber(butt9.Text);
        }

        private void butt4_Click(object sender, EventArgs e)
        {
            AppendNumber(butt4.Text);
        }

        private void butt5_Click(object sender, EventArgs e)
        {
            AppendNumber(butt5.Text);
        }

        private void butt6_Click(object sender, EventArgs e)
        {
            AppendNumber(butt6.Text);
        }

        private void butt1_Click(object sender, EventArgs e)
        {
            AppendNumber(butt1.Text);
        }

        private void butt2_Click(object sender, EventArgs e)
        {
            AppendNumber(butt2.Text);
        }

        private void butt3_Click(object sender, EventArgs e)
        {
            AppendNumber(butt3.Text);
        }

        private void butt0_Click(object sender, EventArgs e)
        {
            AppendNumber(butt0.Text);
        }

        private void inputBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '.' && !inputBox.Text.Contains("."))
            {
                if (inputBox.Text.Length == 0)
                {
                    AppendNumber("0" + decButt.Text);
                }
                else
                {
                    AppendNumber(decButt.Text);
                }
            }
            if (e.KeyChar == (char)Keys.Back)
                return;
            e.Handled = true;
        }

        private void decButt_Click(object sender, EventArgs e)
        {
            AppendNumber(decButt.Text);
        }

        private void erlButt_Click(object sender, EventArgs e)
        {
            Backspace();
        }

        private void addButt_Click(object sender, EventArgs e)
        {
            if (isNewInput)
            {
                if(inputBox.Text=="Math Error")
                {
                    inputBox.Text = "0";
                }
                else
                {
                    eqBox.Text += inputBox.Text + addButt.Text;
                    inputBox.Text = "0";
                    eqBox.SelectionStart = eqBox.Text.Length;  // Move caret to end
                    eqBox.SelectionLength = 0;
                }
                isNewInput = false;
            }
            else
            {
                eqBox.Text += inputBox.Text + addButt.Text;
                inputBox.Text = "0";
                eqBox.SelectionStart = eqBox.Text.Length;  // Move caret to end
                eqBox.SelectionLength = 0;         // Make sure nothing is selected
            }
            

        }
        private void subButt_Click(object sender, EventArgs e)
        {
            eqBox.Text += inputBox.Text + subButt.Text;
            inputBox.Text = "0";
            eqBox.SelectionStart = eqBox.Text.Length;  // Move caret to end
            eqBox.SelectionLength = 0;         // Make sure nothing is selected
        }

        private void mulButt_Click(object sender, EventArgs e)
        {
            eqBox.Text += inputBox.Text + mulButt.Text;
            inputBox.Text = "0";
            eqBox.SelectionStart = eqBox.Text.Length;  // Move caret to end
            eqBox.SelectionLength = 0;         // Make sure nothing is selected
        }

        private void divButt_Click(object sender, EventArgs e)
        {
            eqBox.Text += inputBox.Text + divButt.Text;
            inputBox.Text = "0";
            eqBox.SelectionStart = eqBox.Text.Length;  // Move caret to end
            eqBox.SelectionLength = 0;         // Make sure nothing is selected
        }

        private void perButt_Click(object sender, EventArgs e)
        {
            eqBox.Text += inputBox.Text + perButt.Text;
            inputBox.Text = "0";
            eqBox.SelectionStart = eqBox.Text.Length;  // Move caret to end
            eqBox.SelectionLength = 0;         // Make sure nothing is selected
        }

        private void eqButt_Click(object sender, EventArgs e)
        {
            try
            {
                string expression = eqBox.Text + inputBox.Text;

                var tokens = Tokenize(expression);
                var postfix = InfixToPostfix(tokens);
                double result = EvaluatePostfix(postfix);

                inputBox.Text = result.ToString();
                eqBox.Text = "";
                isNewInput = true;

                string historyEntry = $"{expression} = {result}";
                if (hisListBox.Items.Count == 0 || hisListBox.Items[hisListBox.Items.Count - 1].ToString() != historyEntry)
                {
                    hisListBox.Items.Add(historyEntry);
                }
                hisListBox.TopIndex = hisListBox.Items.Count - 1;

            }
            catch
            {
                inputBox.Text = "Math Error";
                eqBox.Text = "";
                isNewInput = true;
            }
        }

        private void cButt_Click(object sender, EventArgs e)
        {
            eqBox.Text = "";
            inputBox.Text = "0";
        }

        private void denButt_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(inputBox.Text);

                if (val == 0)
                    throw new DivideByZeroException();

                double res = 1 / val;

                if (double.IsInfinity(res) || double.IsNaN(res))
                    throw new Exception();

                inputBox.Text = res.ToString();
                isNewInput = true;
            }
            catch
            {
                inputBox.Text = "Math Error";
                isNewInput = true;
            }
        }

        private void sqButt_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(inputBox.Text);
                double res = val * val;

                if (double.IsInfinity(res))
                    throw new Exception();

                inputBox.Text = res.ToString();
                isNewInput = true;
            }
            catch
            {
                inputBox.Text = "Math Error";
                isNewInput = true;
            }
        }

        private void sqrButt_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(inputBox.Text);

                if (val < 0)
                    throw new Exception();

                double res = Math.Sqrt(val);

                if (double.IsNaN(res))
                    throw new Exception();

                inputBox.Text = res.ToString();
                isNewInput = true;
            }
            catch
            {
                inputBox.Text = "Math Error";
                isNewInput = true;
            }
        }

        private void intButt_Click(object sender, EventArgs e)
        {
            if (inputBox.Text.StartsWith("-"))
                inputBox.Text = inputBox.Text.Substring(1);
            else if (inputBox.Text != "0")
                inputBox.Text = "-" + inputBox.Text;
        }
    }
}
