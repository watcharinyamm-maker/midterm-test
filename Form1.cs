using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        // Class สำหรับเก็บข้อมูลรับซ่อม
        public class RepairItem
        {
            public string ID { get; set; }
            public string Brand { get; set; }
            public string Type { get; set; }
            public string Model { get; set; }
            public string Color { get; set; }
            public string Serial { get; set; }
            public string Symptom { get; set; }
            public string Phone { get; set; }
            public decimal Cost { get; set; }
        }

        List<RepairItem> repairList = new List<RepairItem>();
        int runningID = 1;

        public Form1()
        {
            InitializeComponent();
            SetupGridView();
            // เติมรายการใน ComboBox ประเภท
            cboType.Items.AddRange(new object[] { "Laptop", "Desktop", "Tablet", "Smartphone" });
            cboType.SelectedIndex = 0;
        }

        private void SetupGridView()
        {
            dgvItems.Columns.Clear();
            dgvItems.ColumnCount = 5;
            dgvItems.Columns[0].Name = "รหัส";
            dgvItems.Columns[1].Name = "ยี่ห้อ";
            dgvItems.Columns[2].Name = "รุ่น";
            dgvItems.Columns[3].Name = "อาการ";
            dgvItems.Columns[4].Name = "เบอร์ติดต่อ";
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.MultiSelect = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBrand.Text) || string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบถ้วน");
                return;
            }

            RepairItem item = new RepairItem()
            {
                ID = "REP" + runningID.ToString("D4"),
                Brand = txtBrand.Text,
                Type = cboType.Text,
                Model = txtModel.Text,
                Color = txtColor.Text,
                Serial = txtSerial.Text,
                Symptom = txtSymptom.Text,
                Phone = txtPhone.Text
            };

            repairList.Add(item);
            runningID++;

            dgvItems.Rows.Add(item.ID, item.Brand, item.Model, item.Symptom, item.Phone);

            MessageBox.Show($"บันทึกสำเร็จ! รหัสสินค้าคือ: {item.ID}");
            ClearInput();
        }

        private void ClearInput()
        {
            txtBrand.Clear();
            txtModel.Clear();
            txtColor.Clear();
            txtSerial.Clear();
            txtSymptom.Clear();
            txtPhone.Clear();
        }

        private void txtSearchID_Leave(object sender, EventArgs e)
        {
            string searchID = txtSearchID.Text.Trim();
            var item = repairList.Find(x => x.ID == searchID);

            if (item != null)
            {
                txtShowModel.Text = $"{item.Brand} - {item.Model} ({item.Serial})";
                txtShowSymptom.Text = item.Symptom;
            }
            else
            {
                txtShowModel.Text = "ไม่พบข้อมูล";
                txtShowSymptom.Clear();
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtCost.Text, out decimal cost))
            {
                string receipt = "=== ใบเสร็จรับเงิน ===\n";
                receipt += $"รหัส: {txtSearchID.Text}\n";
                receipt += $"รายการ: {txtShowModel.Text}\n";
                receipt += $"ค่าซ่อม: {cost:N2} บาท\n";
                receipt += "==================";

                MessageBox.Show(receipt, "พิมพ์ใบเสร็จ");
            }
            else
            {
                MessageBox.Show("กรุณากรอกราคาเป็นตัวเลข");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string searchID = txtSearchID.Text.Trim();
            var item = repairList.Find(x => x.ID == searchID);

            if (item != null)
            {
                repairList.Remove(item);

                dgvItems.Rows.Clear();
                foreach (var i in repairList)
                {
                    dgvItems.Rows.Add(i.ID, i.Brand, i.Model, i.Symptom, i.Phone);
                }

                MessageBox.Show("ลบรายการสำเร็จ");
                txtSearchID.Clear();
                txtShowModel.Clear();
                txtShowSymptom.Clear();
            }
            else
            {
                MessageBox.Show("ไม่พบรหัสที่ต้องการลบ");
            }
        }
    }
}
