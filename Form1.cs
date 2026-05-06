using System;
using System.Windows.Forms;

namespace ComplexNumberApp
{
    public partial class Form1 : Form
    {
        private ComplexNumber num1;
        private ComplexNumber num2;

        public Form1()
        {
            InitializeComponent();
            statusLabel.Text = "Ready - Nhập số phức và nhấn Set No1 / Set No2";

            // Optional: Clear textbox sau khi set
            // realTextBox.Clear();
            // imaginaryTextBox.Clear();
        }


        private void firstButton_Click_1(object sender, EventArgs e)
        {
            try
            {
                double r = double.Parse(realTextBox.Text);
                double i = double.Parse(imaginaryTextBox.Text);
                num1 = new ComplexNumber(r, i);
                statusLabel.Text = $"First Complex Number is: {num1}";
            }
            catch
            {
                statusLabel.Text = "Lỗi nhập liệu! Vui lòng nhập số thực.";
            }
        }

        private void secondButton_Click_1(object sender, EventArgs e)
        {
            try
            {
                double r = double.Parse(realTextBox.Text);
                double i = double.Parse(imaginaryTextBox.Text);
                num2 = new ComplexNumber(r, i);
                statusLabel.Text = $"Second Complex Number is: {num2}";
            }
            catch
            {
                statusLabel.Text = "Lỗi nhập liệu! Vui lòng nhập số thực.";
            }
        }

        private void addButton_Click_1(object sender, EventArgs e)
        {
            if (num1 == null || num2 == null)
            {
                statusLabel.Text = "Chưa set đủ 2 số phức!";
                return;
            }
            statusLabel.Text = $"Add = {num1.Add(num2)}";
        }

        private void subtractButton_Click_1(object sender, EventArgs e)
        {
            if (num1 == null || num2 == null)
            {
                statusLabel.Text = "Chưa set đủ 2 số phức!";
                return;
            }
            statusLabel.Text = $"Subtract = {num1.Subtract(num2)}";
        }

        private void multiplyButton_Click_1(object sender, EventArgs e)
        {
            if (num1 == null || num2 == null)
            {
                statusLabel.Text = "Chưa set đủ 2 số phức!";
                return;
            }
            statusLabel.Text = $"Multiply = {num1.Multiply(num2)}";
        }

        private void statusLabel_Click(object sender, EventArgs e)
        {

        }
    }
}