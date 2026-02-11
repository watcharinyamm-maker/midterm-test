namespace WinFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Text = "Form1: ระบบร้านซ่อมคอมพิวเตอร์";

            // Left GroupBox - บันทึกข้อมูลรับซ่อม
            groupBox1 = new GroupBox();
            groupBox1.Text = "บันทึกข้อมูลรับซ่อม";
            groupBox1.Location = new Point(10, 10);
            groupBox1.Size = new Size(480, 300);

            var lblBrand = new Label();
            lblBrand.Text = "ยี่ห้อ (Brand):";
            lblBrand.Location = new Point(10, 25);
            lblBrand.AutoSize = true;
            txtBrand = new TextBox();
            txtBrand.Location = new Point(120, 22);
            txtBrand.Width = 340;

            var lblType = new Label();
            lblType.Text = "ประเภท (Type):";
            lblType.Location = new Point(10, 60);
            lblType.AutoSize = true;
            cboType = new ComboBox();
            cboType.Location = new Point(120, 57);
            cboType.Width = 200;

            var lblModel = new Label();
            lblModel.Text = "รุ่น (Model):";
            lblModel.Location = new Point(10, 95);
            lblModel.AutoSize = true;
            txtModel = new TextBox();
            txtModel.Location = new Point(120, 92);
            txtModel.Width = 340;

            var lblColor = new Label();
            lblColor.Text = "สี (Color):";
            lblColor.Location = new Point(10, 130);
            lblColor.AutoSize = true;
            txtColor = new TextBox();
            txtColor.Location = new Point(120, 127);
            txtColor.Width = 200;

            var lblSerial = new Label();
            lblSerial.Text = "Serial Number:";
            lblSerial.Location = new Point(10, 165);
            lblSerial.AutoSize = true;
            txtSerial = new TextBox();
            txtSerial.Location = new Point(120, 162);
            txtSerial.Width = 200;

            var lblSymptom = new Label();
            lblSymptom.Text = "อาการเสีย:";
            lblSymptom.Location = new Point(10, 200);
            lblSymptom.AutoSize = true;
            txtSymptom = new TextBox();
            txtSymptom.Location = new Point(120, 197);
            txtSymptom.Width = 340;
            txtSymptom.Height = 50;
            txtSymptom.Multiline = true;

            var lblPhone = new Label();
            lblPhone.Text = "เบอร์โทรลูกค้า:";
            lblPhone.Location = new Point(10, 260);
            lblPhone.AutoSize = true;
            txtPhone = new TextBox();
            txtPhone.Location = new Point(120, 257);
            txtPhone.Width = 200;

            btnAdd = new Button();
            btnAdd.Text = "+ เพิ่มข้อมูล";
            btnAdd.BackColor = Color.LightGreen;
            btnAdd.Location = new Point(340, 252);
            btnAdd.Size = new Size(120, 30);
            btnAdd.Click += btnAdd_Click;

            groupBox1.Controls.AddRange(new Control[] { lblBrand, txtBrand, lblType, cboType, lblModel, txtModel, lblColor, txtColor, lblSerial, txtSerial, lblSymptom, txtSymptom, lblPhone, txtPhone, btnAdd });

            // Right GroupBox - ออกใบเสร็จ / คิดเงิน
            groupBox2 = new GroupBox();
            groupBox2.Text = "ออกใบเสร็จ / คิดเงิน";
            groupBox2.Location = new Point(500, 10);
            groupBox2.Size = new Size(480, 220);

            var lblSearch = new Label();
            lblSearch.Text = "ค้นหารหัสสินค้า:";
            lblSearch.Location = new Point(10, 25);
            lblSearch.AutoSize = true;
            txtSearchID = new TextBox();
            txtSearchID.Location = new Point(120, 22);
            txtSearchID.Width = 200;
            txtSearchID.Leave += txtSearchID_Leave;

            var sep = new Label();
            sep.BorderStyle = BorderStyle.Fixed3D;
            sep.Location = new Point(10, 55);
            sep.Size = new Size(450, 2);

            var lblShowModel = new Label();
            lblShowModel.Text = "ข้อมูลสินค้า (รุ่น/ยี่ห้อ):";
            lblShowModel.Location = new Point(10, 70);
            lblShowModel.AutoSize = true;
            txtShowModel = new TextBox();
            txtShowModel.Location = new Point(10, 90);
            txtShowModel.Width = 440;
            txtShowModel.Enabled = false;

            var lblShowSymptom = new Label();
            lblShowSymptom.Text = "อาการที่แจ้งซ่อม:";
            lblShowSymptom.Location = new Point(10, 120);
            lblShowSymptom.AutoSize = true;
            txtShowSymptom = new TextBox();
            txtShowSymptom.Location = new Point(10, 140);
            txtShowSymptom.Width = 440;
            txtShowSymptom.Enabled = false;

            var lblCost = new Label();
            lblCost.Text = "ราคาค่าซ่อม (บาท):";
            lblCost.Location = new Point(10, 170);
            lblCost.AutoSize = true;
            txtCost = new TextBox();
            txtCost.Location = new Point(140, 167);
            txtCost.Width = 120;

            btnCalculate = new Button();
            btnCalculate.Text = "$ คิดเงิน/พิมพ์";
            btnCalculate.Location = new Point(300, 162);
            btnCalculate.Size = new Size(120, 30);
            btnCalculate.Click += btnCalculate_Click;

            btnDelete = new Button();
            btnDelete.Text = "X ลบรายการ";
            btnDelete.Location = new Point(420, 162);
            btnDelete.Size = new Size(80, 30);
            btnDelete.Click += btnDelete_Click;

            groupBox2.Controls.AddRange(new Control[] { lblSearch, txtSearchID, sep, lblShowModel, txtShowModel, lblShowSymptom, txtShowSymptom, lblCost, txtCost, btnCalculate, btnDelete });

            // Bottom GroupBox - รายการสินค้าทั้งหมด
            groupBox3 = new GroupBox();
            groupBox3.Text = "รายการสินค้าทั้งหมด";
            groupBox3.Location = new Point(10, 320);
            groupBox3.Size = new Size(970, 220);

            dgvItems = new DataGridView();
            dgvItems.Location = new Point(10, 25);
            dgvItems.Size = new Size(950, 180);
            dgvItems.ReadOnly = true;

            groupBox3.Controls.Add(dgvItems);

            // PictureBox Logo
            pictureBoxLogo = new PictureBox();
            pictureBoxLogo.Location = new Point(10, 550);
            pictureBoxLogo.Size = new Size(200, 40);
            pictureBoxLogo.BackColor = Color.LightGray;
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.CenterImage;

            Controls.AddRange(new Control[] { groupBox1, groupBox2, groupBox3, pictureBoxLogo });

            // Declare controls to the class (will be initialized above)
            // ... these are fields declared below
        }

        #endregion

        // Controls
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private TextBox txtBrand;
        private ComboBox cboType;
        private TextBox txtModel;
        private TextBox txtColor;
        private TextBox txtSerial;
        private TextBox txtSymptom;
        private TextBox txtPhone;
        private Button btnAdd;
        private TextBox txtSearchID;
        private TextBox txtShowModel;
        private TextBox txtShowSymptom;
        private TextBox txtCost;
        private Button btnCalculate;
        private Button btnDelete;
        private DataGridView dgvItems;
        private PictureBox pictureBoxLogo;
    }
}
