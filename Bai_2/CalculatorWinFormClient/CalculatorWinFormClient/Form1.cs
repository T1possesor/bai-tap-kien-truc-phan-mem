using System;
using System.Windows.Forms;
using CalculatorWinFormClient.CalculatorServiceRef;

namespace CalculatorWinFormClient
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool TryGetInput(out int num1, out int num2)
        {
            num1 = 0;
            num2 = 0;

            if (!int.TryParse(txtNum1.Text.Trim(), out num1))
            {
                MessageBox.Show("Vui lòng nhập số thứ nhất hợp lệ.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNum1.Focus();
                return false;
            }

            if (!int.TryParse(txtNum2.Text.Trim(), out num2))
            {
                MessageBox.Show("Vui lòng nhập số thứ hai hợp lệ.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNum2.Focus();
                return false;
            }

            return true;
        }

        private CalculatorWsImplClient CreateClient()
        {
            return new CalculatorWsImplClient();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryGetInput(out int num1, out int num2))
                return;

            try
            {
                var client = CreateClient();
                var result = client.add(num1, num2);
                txtResult.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gọi phép cộng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (!TryGetInput(out int num1, out int num2))
                return;

            try
            {
                var client = CreateClient();
                var result = client.subtract(num1, num2);
                txtResult.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gọi phép trừ: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            if (!TryGetInput(out int num1, out int num2))
                return;

            try
            {
                var client = CreateClient();
                var result = client.multiply(num1, num2);
                txtResult.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gọi phép nhân: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            if (!TryGetInput(out int num1, out int num2))
                return;

            if (num2 == 0)
            {
                MessageBox.Show("Không thể chia cho 0.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNum2.Focus();
                return;
            }

            try
            {
                var client = CreateClient();
                var result = client.divide(num1, num2);
                txtResult.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gọi phép chia: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}