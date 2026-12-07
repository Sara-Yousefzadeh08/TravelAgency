namespace TravelAgency.Forms
{
    partial class AddAirLine
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddAirLine));
            txtTel = new TextBox();
            txtCode = new TextBox();
            txtName = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            btnAdd = new Button();
            panel1 = new Panel();
            rdiodom = new RadioButton();
            cmbManager = new ComboBox();
            label4 = new Label();
            textBox2 = new TextBox();
            panel2 = new Panel();
            dgvSalePerson = new DataGridView();
            toolStrip1 = new ToolStrip();
            toolStripButton1 = new ToolStripButton();
            textBox1 = new TextBox();
            button3 = new Button();
            Id = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            nationalcode = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSalePerson).BeginInit();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtTel
            // 
            txtTel.Location = new Point(344, 147);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(192, 23);
            txtTel.TabIndex = 23;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(344, 111);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(192, 23);
            txtCode.TabIndex = 22;
            // 
            // txtName
            // 
            txtName.Location = new Point(344, 73);
            txtName.Name = "txtName";
            txtName.Size = new Size(192, 23);
            txtName.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(541, 111);
            label2.Name = "label2";
            label2.Size = new Size(112, 19);
            label2.TabIndex = 17;
            label2.Text = ": کد دو حرفی  ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(551, 73);
            label1.Name = "label1";
            label1.Size = new Size(94, 19);
            label1.TabIndex = 16;
            label1.Text = " : نام ایرلاین ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(548, 147);
            label3.Name = "label3";
            label3.Size = new Size(105, 19);
            label3.TabIndex = 18;
            label3.Text = ": شماره تلفن ";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.ActiveCaption;
            btnAdd.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(310, 185);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(28, 23);
            btnAdd.TabIndex = 29;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(rdiodom);
            panel1.Controls.Add(cmbManager);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtTel);
            panel1.Controls.Add(txtCode);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(645, 243);
            panel1.TabIndex = 33;
            // 
            // rdiodom
            // 
            rdiodom.AutoSize = true;
            rdiodom.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdiodom.Location = new Point(243, 74);
            rdiodom.Name = "rdiodom";
            rdiodom.Size = new Size(108, 22);
            rdiodom.TabIndex = 36;
            rdiodom.TabStop = true;
            rdiodom.Text = "خارجی است";
            rdiodom.UseVisualStyleBackColor = true;
            // 
            // cmbManager
            // 
            cmbManager.FormattingEnabled = true;
            cmbManager.Location = new Point(344, 186);
            cmbManager.Name = "cmbManager";
            cmbManager.Size = new Size(192, 23);
            cmbManager.TabIndex = 35;
            cmbManager.SelectedIndexChanged += cmbManager_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(558, 185);
            label4.Name = "label4";
            label4.Size = new Size(87, 18);
            label4.TabIndex = 34;
            label4.Text = ": مدیر ایرلاین";
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.InactiveCaption;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Dock = DockStyle.Top;
            textBox2.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(0, 0);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(643, 38);
            textBox2.TabIndex = 33;
            textBox2.Text = "اطلاعات اصلی ایرلاین";
            textBox2.TextAlign = HorizontalAlignment.Right;
            textBox2.UseWaitCursor = true;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(dgvSalePerson);
            panel2.Controls.Add(toolStrip1);
            panel2.Controls.Add(textBox1);
            panel2.Location = new Point(12, 261);
            panel2.Name = "panel2";
            panel2.Size = new Size(645, 274);
            panel2.TabIndex = 34;
            // 
            // dgvSalePerson
            // 
            dgvSalePerson.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSalePerson.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSalePerson.Columns.AddRange(new DataGridViewColumn[] { Id, FullName, nationalcode });
            dgvSalePerson.Location = new Point(16, 64);
            dgvSalePerson.Name = "dgvSalePerson";
            dgvSalePerson.RightToLeft = RightToLeft.Yes;
            dgvSalePerson.Size = new Size(624, 192);
            dgvSalePerson.TabIndex = 3;
            dgvSalePerson.CellContentClick += dgvSalePerson_CellContentClick;
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = Color.Gainsboro;
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton1 });
            toolStrip1.Location = new Point(0, 27);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.RightToLeft = RightToLeft.Yes;
            toolStrip1.Size = new Size(643, 26);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButton1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(97, 23);
            toolStripButton1.Text = "شخص جدید";
            toolStripButton1.Click += toolStripButton1_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.InactiveCaption;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Dock = DockStyle.Top;
            textBox1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(0, 0);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(643, 27);
            textBox1.TabIndex = 0;
            textBox1.Text = "کارشناسان فروش";
            textBox1.TextAlign = HorizontalAlignment.Right;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.Highlight;
            button3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(539, 541);
            button3.Name = "button3";
            button3.Size = new Size(126, 36);
            button3.TabIndex = 35;
            button3.Text = "ذخیره ایرلاین";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // Id
            // 
            Id.HeaderText = "Id";
            Id.Name = "Id";
            // 
            // FullName
            // 
            FullName.DataPropertyName = "FullName";
            FullName.HeaderText = "نام";
            FullName.Name = "FullName";
            // 
            // nationalcode
            // 
            nationalcode.DataPropertyName = "NationalNo";
            nationalcode.HeaderText = "کدملی";
            nationalcode.Name = "nationalcode";
            // 
            // AddAirLine
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(669, 589);
            Controls.Add(button3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "AddAirLine";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddAirLine";
            Load += AddAirLine_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSalePerson).EndInit();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtTel;
        private TextBox txtCode;
        private TextBox txtName;
        private Label label2;
        private Label label1;
        private Label label3;
        private Button btnAdd;
        private Panel panel1;
        private Panel panel2;
        private TextBox textBox2;
        private ComboBox cmbManager;
        private Label label4;
        private TextBox textBox1;
        private Button button3;
        private RadioButton rdiodom;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private DataGridView dgvSalePerson;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn nationalcode;
    }
}