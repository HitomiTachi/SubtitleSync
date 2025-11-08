using System;
using System.Linq;
using System.Windows.Forms;

namespace SubtitleSync
{
    public partial class Form1 : Form
    {
        private bool isFormatting = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            var start = txtStart.Text.Trim();
            var end = txtEnd.Text.Trim();
            try
            {
                var result = TimeDiffService.ComputeDiff(start, end);
                lblResult.Text = "Kết quả: " + result;
            }
            catch (FormatException)
            {
                lblResult.Text = "Lỗi: Sai định dạng thời gian. Ví dụ đúng: 0:22:44.950";
            }
            catch (InvalidOperationException)
            {
                lblResult.Text = "Lỗi: Thời gian kết thúc nhỏ hơn thời gian bắt đầu.";
            }
            catch (Exception)
            {
                lblResult.Text = "Đã xảy ra lỗi không xác định.";
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            var text = lblResult.Text;
            if (!string.IsNullOrEmpty(text) && text.StartsWith("Kết quả: "))
            {
                var parts = text.Split(new[] { "Kết quả: " }, StringSplitOptions.None);
                if (parts.Length == 2)
                {
                    var timePart = parts[1].Trim();
                    try
                    {
                        Clipboard.SetText(timePart);
                        MessageBox.Show("Đã copy kết quả vào clipboard.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch
                    {
                        MessageBox.Show("Không thể copy vào clipboard.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                isFormatting = true;
                txtStart.Text = string.Empty;
                txtEnd.Text = string.Empty;
                lblResult.Text = string.Empty;
            }
            finally
            {
                isFormatting = false;
            }
        }

        private void txtEnd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnCalc_Click(this, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void txtStart_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits and control keys
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtEnd_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits and control keys
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtStart_TextChanged(object sender, EventArgs e)
        {
            if (isFormatting) return;
            FormatTextBoxTime(txtStart);
        }

        private void txtEnd_TextChanged(object sender, EventArgs e)
        {
            if (isFormatting) return;
            FormatTextBoxTime(txtEnd);
        }

        private void FormatTextBoxTime(TextBox tb)
        {
            try
            {
                isFormatting = true;
                int sel = tb.SelectionStart;
                // Extract digits only
                var digits = new string(tb.Text.Where(char.IsDigit).ToArray());
                if (digits.Length > 9)
                    digits = digits.Substring(0, 9);

                string formatted = "";
                int len = digits.Length;
                if (len == 0)
                {
                    formatted = string.Empty;
                }
                else if (len <= 2)
                {
                    // hours only (partial)
                    formatted = digits;
                }
                else if (len <= 4)
                {
                    // hh:mm (minutes partial)
                    var hh = digits.Substring(0, 2);
                    var mm = digits.Substring(2);
                    formatted = hh + ":" + mm;
                }
                else if (len <= 6)
                {
                    // hh:mm:ss (seconds partial)
                    var hh = digits.Substring(0, 2);
                    var mm = digits.Substring(2, 2);
                    var ss = digits.Substring(4);
                    formatted = hh + ":" + mm + ":" + ss;
                }
                else
                {
                    // hh:mm:ss.mmm (milliseconds partial)
                    var hh = digits.Substring(0, 2);
                    var mm = digits.Substring(2, 2);
                    var ss = digits.Substring(4, 2);
                    var ms = digits.Substring(6);
                    formatted = hh + ":" + mm + ":" + ss + "." + ms;
                }

                tb.Text = formatted;
                // place caret at end
                tb.SelectionStart = tb.Text.Length;
            }
            finally
            {
                isFormatting = false;
            }
        }
    }
}
