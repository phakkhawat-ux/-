namespace งานท่านเจ
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpEntry;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.Label lblSerial;
        private System.Windows.Forms.TextBox txtSerial;
        private System.Windows.Forms.Label lblProblem;
        private System.Windows.Forms.TextBox txtProblem;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Button btnAdd;

        private System.Windows.Forms.GroupBox grpReceipt;
        private System.Windows.Forms.Label lblReceiptCode;
        private System.Windows.Forms.TextBox txtReceiptCode;
        private System.Windows.Forms.Label lblRBrand;
        private System.Windows.Forms.TextBox txtRBrand;
        private System.Windows.Forms.Label lblRType;
        private System.Windows.Forms.TextBox txtRType;
        private System.Windows.Forms.Label lblRModel;
        private System.Windows.Forms.TextBox txtRModel;
        private System.Windows.Forms.Label lblRColor;
        private System.Windows.Forms.TextBox txtRColor;
        private System.Windows.Forms.Label lblRSerial;
        private System.Windows.Forms.TextBox txtRSerial;
        private System.Windows.Forms.Label lblRProblem;
        private System.Windows.Forms.TextBox txtRProblem;
        private System.Windows.Forms.Label lblRPhone;
        private System.Windows.Forms.TextBox txtRPhone;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnDelete;

        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.PictureBox pbLogo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Text = "Repair Shop - สถานะรายการซ่อม";
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);

            // Left: Entry Group
            grpEntry = new System.Windows.Forms.GroupBox();
            grpEntry.Text = "บันทึกข้อมูล";
            grpEntry.Location = new System.Drawing.Point(12, 12);
            grpEntry.Size = new System.Drawing.Size(380, 360);
            grpEntry.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;

            int lx = 12, ly = 24, lblW = 80, ctrlW = 260, hGap = 8, vGap = 32;

            lblBrand = new System.Windows.Forms.Label() { Text = "ยี่ห้อ:", Location = new System.Drawing.Point(lx, ly), Size = new System.Drawing.Size(lblW, 23) };
            txtBrand = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(lx + lblW + hGap, ly), Size = new System.Drawing.Size(ctrlW, 23) };
            ly += vGap;

            lblType = new System.Windows.Forms.Label() { Text = "ประเภท:", Location = new System.Drawing.Point(lx, ly), Size = new System.Drawing.Size(lblW, 23) };
            cmbType = new System.Windows.Forms.ComboBox() { Location = new System.Drawing.Point(lx + lblW + hGap, ly), Size = new System.Drawing.Size(ctrlW, 23), DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new object[] { "Laptop", "Desktop", "All-In-One", "Tablet", "อื่นๆ" });
            ly += vGap;

            lblModel = new System.Windows.Forms.Label() { Text = "รุ่น:", Location = new System.Drawing.Point(lx, ly), Size = new System.Drawing.Size(lblW, 23) };
            txtModel = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(lx + lblW + hGap, ly), Size = new System.Drawing.Size(ctrlW, 23) };
            ly += vGap;

            lblColor = new System.Windows.Forms.Label() { Text = "สี:", Location = new System.Drawing.Point(lx, ly), Size = new System.Drawing.Size(lblW, 23) };
            txtColor = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(lx + lblW + hGap, ly), Size = new System.Drawing.Size(ctrlW, 23) };
            ly += vGap;

            lblSerial = new System.Windows.Forms.Label() { Text = "Serial No.:", Location = new System.Drawing.Point(lx, ly), Size = new System.Drawing.Size(lblW, 23) };
            txtSerial = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(lx + lblW + hGap, ly), Size = new System.Drawing.Size(ctrlW, 23) };
            ly += vGap;

            lblProblem = new System.Windows.Forms.Label() { Text = "อาการเสีย:", Location = new System.Drawing.Point(lx, ly), Size = new System.Drawing.Size(lblW, 23) };
            txtProblem = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(lx + lblW + hGap, ly), Size = new System.Drawing.Size(ctrlW, 60), Multiline = true, ScrollBars = System.Windows.Forms.ScrollBars.Vertical };
            ly += vGap + 36;

            lblPhone = new System.Windows.Forms.Label() { Text = "เบอร์โทร:", Location = new System.Drawing.Point(lx, ly), Size = new System.Drawing.Size(lblW, 23) };
            txtPhone = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(lx + lblW + hGap, ly), Size = new System.Drawing.Size(ctrlW, 23) };
            ly += vGap + 6;

            btnAdd = new System.Windows.Forms.Button() { Text = "เพิ่มรายการ", Location = new System.Drawing.Point(lx + lblW + hGap, ly), Size = new System.Drawing.Size(120, 30), BackColor = System.Drawing.Color.FromArgb(72, 133, 237), ForeColor = System.Drawing.Color.White, FlatStyle = System.Windows.Forms.FlatStyle.Flat };
            btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            grpEntry.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblBrand, txtBrand, lblType, cmbType, lblModel, txtModel, lblColor, txtColor,
                lblSerial, txtSerial, lblProblem, txtProblem, lblPhone, txtPhone, btnAdd
            });

            // Right: Receipt Group
            grpReceipt = new System.Windows.Forms.GroupBox();
            grpReceipt.Text = "พิมพ์ใบเสร็จ";
            grpReceipt.Location = new System.Drawing.Point(410, 12);
            grpReceipt.Size = new System.Drawing.Size(578, 360);
            grpReceipt.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

            int rx = 12, ry = 24, rlblW = 120, rctrlW = 420, rvGap = 32;

            lblReceiptCode = new System.Windows.Forms.Label() { Text = "รหัสสินค้า:", Location = new System.Drawing.Point(rx, ry), Size = new System.Drawing.Size(rlblW, 23) };
            txtReceiptCode = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(rx + rlblW, ry), Size = new System.Drawing.Size(200, 23) }; // editable
            ry += rvGap;

            lblRBrand = new System.Windows.Forms.Label() { Text = "ยี่ห้อ:", Location = new System.Drawing.Point(rx, ry), Size = new System.Drawing.Size(rlblW, 23) };
            txtRBrand = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(rx + rlblW, ry), Size = new System.Drawing.Size(rctrlW, 23), Enabled = false };
            ry += rvGap;

            lblRType = new System.Windows.Forms.Label() { Text = "ประเภท:", Location = new System.Drawing.Point(rx, ry), Size = new System.Drawing.Size(rlblW, 23) };
            txtRType = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(rx + rlblW, ry), Size = new System.Drawing.Size(rctrlW, 23), Enabled = false };
            ry += rvGap;

            lblRModel = new System.Windows.Forms.Label() { Text = "รุ่น:", Location = new System.Drawing.Point(rx, ry), Size = new System.Drawing.Size(rlblW, 23) };
            txtRModel = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(rx + rlblW, ry), Size = new System.Drawing.Size(rctrlW, 23), Enabled = false };
            ry += rvGap;

            lblRColor = new System.Windows.Forms.Label() { Text = "สี:", Location = new System.Drawing.Point(rx, ry), Size = new System.Drawing.Size(rlblW, 23) };
            txtRColor = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(rx + rlblW, ry), Size = new System.Drawing.Size(rctrlW, 23), Enabled = false };
            ry += rvGap;

            lblRSerial = new System.Windows.Forms.Label() { Text = "Serial No.:", Location = new System.Drawing.Point(rx, ry), Size = new System.Drawing.Size(rlblW, 23) };
            txtRSerial = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(rx + rlblW, ry), Size = new System.Drawing.Size(rctrlW, 23), Enabled = false };
            ry += rvGap;

            lblRProblem = new System.Windows.Forms.Label() { Text = "อาการเสีย:", Location = new System.Drawing.Point(rx, ry), Size = new System.Drawing.Size(rlblW, 23) };
            txtRProblem = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(rx + rlblW, ry), Size = new System.Drawing.Size(rctrlW, 60), Multiline = true, Enabled = false };
            ry += rvGap + 36;

            lblRPhone = new System.Windows.Forms.Label() { Text = "เบอร์โทร:", Location = new System.Drawing.Point(rx, ry), Size = new System.Drawing.Size(rlblW, 23) };
            txtRPhone = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(rx + rlblW, ry), Size = new System.Drawing.Size(rctrlW, 23), Enabled = false };
            ry += rvGap;

            lblPrice = new System.Windows.Forms.Label() { Text = "ราคาซ่อม:", Location = new System.Drawing.Point(rx, ry), Size = new System.Drawing.Size(rlblW, 23) };
            txtPrice = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(rx + rlblW, ry), Size = new System.Drawing.Size(160, 23) }; // editable
            ry += rvGap + 4;

            btnCalculate = new System.Windows.Forms.Button() { Text = "คิดเงิน / พิมพ์ใบเสร็จ", Location = new System.Drawing.Point(rx + rlblW, ry), Size = new System.Drawing.Size(160, 36), BackColor = System.Drawing.Color.FromArgb(34, 153, 84), ForeColor = System.Drawing.Color.White, FlatStyle = System.Windows.Forms.FlatStyle.Flat };
            btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            btnDelete = new System.Windows.Forms.Button() { Text = "ลบรายการ", Location = new System.Drawing.Point(rx + rlblW + 180, ry), Size = new System.Drawing.Size(120, 36), BackColor = System.Drawing.Color.FromArgb(220, 53, 69), ForeColor = System.Drawing.Color.White, FlatStyle = System.Windows.Forms.FlatStyle.Flat };
            btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            grpReceipt.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblReceiptCode, txtReceiptCode, lblRBrand, txtRBrand, lblRType, txtRType,
                lblRModel, txtRModel, lblRColor, txtRColor, lblRSerial, txtRSerial,
                lblRProblem, txtRProblem, lblRPhone, txtRPhone, lblPrice, txtPrice,
                btnCalculate, btnDelete
            });

            // Bottom: List Group
            grpList = new System.Windows.Forms.GroupBox();
            grpList.Text = "รายการที่บันทึก";
            grpList.Location = new System.Drawing.Point(12, 388);
            grpList.Size = new System.Drawing.Size(976, 200);
            grpList.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            dgvItems = new System.Windows.Forms.DataGridView();
            dgvItems.Location = new System.Drawing.Point(12, 22);
            dgvItems.Size = new System.Drawing.Size(952, 120);
            dgvItems.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvItems.ReadOnly = true;
            dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvItems.MultiSelect = false;
            dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.AllowUserToAddRows = false;
            dgvItems.SelectionChanged += new System.EventHandler(this.dgvItems_SelectionChanged);

            dgvItems.Columns.Add("Code", "รหัส");
            dgvItems.Columns.Add("Brand", "ยี่ห้อ");
            dgvItems.Columns.Add("Type", "ประเภท");
            dgvItems.Columns.Add("Model", "รุ่น");
            dgvItems.Columns.Add("Color", "สี");
            dgvItems.Columns.Add("Serial", "Serial No.");
            dgvItems.Columns.Add("Problem", "อาการเสีย");
            dgvItems.Columns.Add("Phone", "เบอร์โทร");
            dgvItems.Columns.Add("Price", "ราคา");

            grpList.Controls.Add(dgvItems);

            // Logo PictureBox below DataGridView (inside bottom area but outside grid region)
            pbLogo = new System.Windows.Forms.PictureBox();
            pbLogo.Location = new System.Drawing.Point(12, 150);
            pbLogo.Size = new System.Drawing.Size(200, 40);
            pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pbLogo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            grpList.Controls.Add(pbLogo);

            // Add groups to form
            this.Controls.AddRange(new System.Windows.Forms.Control[] { grpEntry, grpReceipt, grpList });

            // Load event for logo
            this.Load += new System.EventHandler(this.Form1_Load);
        }

        #endregion
    }
}