using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace งานท่านเจ
{
    public partial class Form1 : Form
    {
        private int _nextId = 1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Try to load logo.png from application directory
            try
            {
                string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png");
                if (File.Exists(logoPath))
                {
                    pbLogo.Image = Image.FromFile(logoPath);
                }
                else
                {
                    // leave empty or you can set a default color
                    pbLogo.BackColor = Color.Transparent;
                }
            }
            catch
            {
                // ignore image load errors
                pbLogo.BackColor = Color.Transparent;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Basic validation: brand, type, model, serial, phone required
            if (string.IsNullOrWhiteSpace(txtBrand.Text) ||
                cmbType.SelectedIndex < 0 ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtSerial.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("กรุณาใส่ข้อมูลยี่ห้อ, ประเภท, รุ่น, Serial และเบอร์โทร ก่อนเพิ่มรายการ", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string code = GenerateCode();
            dgvItems.Rows.Add(code,
                              txtBrand.Text.Trim(),
                              cmbType.SelectedItem?.ToString() ?? "",
                              txtModel.Text.Trim(),
                              txtColor.Text.Trim(),
                              txtSerial.Text.Trim(),
                              txtProblem.Text.Trim(),
                              txtPhone.Text.Trim(),
                              "0.00");

            ClearEntryFields();
        }

        private string GenerateCode()
        {
            // Simple incremental code: ITM0001
            string code = $"ITM{_nextId:0000}";
            _nextId++;
            return code;
        }

        private void ClearEntryFields()
        {
            txtBrand.Clear();
            cmbType.SelectedIndex = -1;
            txtModel.Clear();
            txtColor.Clear();
            txtSerial.Clear();
            txtProblem.Clear();
            txtPhone.Clear();
            txtBrand.Focus();
        }

        private void dgvItems_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0)
            {
                ClearReceiptFields();
                return;
            }

            var row = dgvItems.SelectedRows[0];
            txtReceiptCode.Text = row.Cells["Code"].Value?.ToString();
            txtRBrand.Text = row.Cells["Brand"].Value?.ToString();
            txtRType.Text = row.Cells["Type"].Value?.ToString();
            txtRModel.Text = row.Cells["Model"].Value?.ToString();
            txtRColor.Text = row.Cells["Color"].Value?.ToString();
            txtRSerial.Text = row.Cells["Serial"].Value?.ToString();
            txtRProblem.Text = row.Cells["Problem"].Value?.ToString();
            txtRPhone.Text = row.Cells["Phone"].Value?.ToString();
            txtPrice.Text = row.Cells["Price"].Value?.ToString();

            // Ensure only txtReceiptCode and txtPrice are editable (others remain disabled)
            txtReceiptCode.Enabled = true;
            txtPrice.Enabled = true;
            txtRBrand.Enabled = false;
            txtRType.Enabled = false;
            txtRModel.Enabled = false;
            txtRColor.Enabled = false;
            txtRSerial.Enabled = false;
            txtRProblem.Enabled = false;
            txtRPhone.Enabled = false;
        }

        private void ClearReceiptFields()
        {
            txtReceiptCode.Clear();
            txtRBrand.Clear();
            txtRType.Clear();
            txtRModel.Clear();
            txtRColor.Clear();
            txtRSerial.Clear();
            txtRProblem.Clear();
            txtRPhone.Clear();
            txtPrice.Clear();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกสินค้าที่ต้องการคิดเงิน", "ไม่มีรายการ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price < 0)
            {
                MessageBox.Show("กรุณาใส่ราคาซ่อมที่ถูกต้อง", "ราคาผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvItems.SelectedRows[0];
            // Update price in grid
            row.Cells["Price"].Value = price.ToString("F2");

            // Simulate printing a receipt: show summary
            string receipt = $"--- ใบเสร็จรับเงิน ---\r\n" +
                             $"รหัส: {txtReceiptCode.Text}\r\n" +
                             $"ยี่ห้อ: {txtRBrand.Text}\r\n" +
                             $"รุ่น: {txtRModel.Text}\r\n" +
                             $"อาการ: {txtRProblem.Text}\r\n" +
                             $"เบอร์: {txtRPhone.Text}\r\n" +
                             $"ราคารวม: {price:C2}\r\n" +
                             $"--------------------";

            MessageBox.Show(receipt, "พิมพ์ใบเสร็จ (ทดสอบ)", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกรายการที่ต้องการลบ", "ไม่มีรายการ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dgvItems.SelectedRows[0];
            if (MessageBox.Show($"ต้องการลบรายการ {row.Cells["Code"].Value}?", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvItems.Rows.Remove(row);
                ClearReceiptFields();
            }
        }
    }
}