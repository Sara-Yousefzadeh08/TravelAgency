namespace TravelAgency.Forms
{
    partial class AddAgency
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddAgency));
            panel1 = new Panel();
            panel2 = new Panel();
            toolStrip1 = new ToolStrip();
            btnSalePerson = new ToolStripButton();
            dgvSalePerson = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            ManagerName = new DataGridViewTextBoxColumn();
            NationalCode = new DataGridViewTextBoxColumn();
            cmbManager = new ComboBox();
            cmbCity = new ComboBox();
            txtAdrres = new TextBox();
            txtTel = new TextBox();
            txtName = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            txtSave = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSalePerson).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(cmbManager);
            panel1.Controls.Add(cmbCity);
            panel1.Controls.Add(txtAdrres);
            panel1.Controls.Add(txtTel);
            panel1.Controls.Add(txtName);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(textBox1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(860, 556);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(toolStrip1);
            panel2.Controls.Add(dgvSalePerson);
            panel2.Location = new Point(16, 248);
            panel2.Name = "panel2";
            panel2.Size = new Size(832, 296);
            panel2.TabIndex = 17;
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnSalePerson });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.RightToLeft = RightToLeft.Yes;
            toolStrip1.Size = new Size(832, 25);
            toolStrip1.TabIndex = 17;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnSalePerson
            // 
            btnSalePerson.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSalePerson.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalePerson.Image = (Image)resources.GetObject("btnSalePerson.Image");
            btnSalePerson.ImageTransparentColor = Color.Magenta;
            btnSalePerson.Name = "btnSalePerson";
            btnSalePerson.Size = new Size(122, 22);
            btnSalePerson.Text = "کارشناسان فروش";
            btnSalePerson.Click += btnSalePerson_Click;
            // 
            // dgvSalePerson
            // 
            dgvSalePerson.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSalePerson.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSalePerson.Columns.AddRange(new DataGridViewColumn[] { Id, ManagerName, NationalCode });
            dgvSalePerson.Location = new Point(16, 40);
            dgvSalePerson.Name = "dgvSalePerson";
            dgvSalePerson.RightToLeft = RightToLeft.Yes;
            dgvSalePerson.Size = new Size(840, 256);
            dgvSalePerson.TabIndex = 16;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id";
            Id.Name = "Id";
            // 
            // ManagerName
            // 
            ManagerName.DataPropertyName = "FullName";
            ManagerName.HeaderText = "نام";
            ManagerName.Name = "ManagerName";
            // 
            // NationalCode
            // 
            NationalCode.DataPropertyName = "NationalNo";
            NationalCode.HeaderText = "کدملی";
            NationalCode.Name = "NationalCode";
            // 
            // cmbManager
            // 
            cmbManager.FormattingEnabled = true;
            cmbManager.Location = new Point(648, 160);
            cmbManager.Name = "cmbManager";
            cmbManager.Size = new Size(121, 23);
            cmbManager.TabIndex = 12;
            cmbManager.SelectedIndexChanged += cmbManager_SelectedIndexChanged;
            // 
            // cmbCity
            // 
            cmbCity.FormattingEnabled = true;
            cmbCity.Location = new Point(648, 120);
            cmbCity.Name = "cmbCity";
            cmbCity.Size = new Size(121, 23);
            cmbCity.TabIndex = 11;
            // 
            // txtAdrres
            // 
            txtAdrres.Location = new Point(424, 192);
            txtAdrres.Multiline = true;
            txtAdrres.Name = "txtAdrres";
            txtAdrres.Size = new Size(351, 43);
            txtAdrres.TabIndex = 10;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(520, 80);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(248, 23);
            txtTel.TabIndex = 7;
            // 
            // txtName
            // 
            txtName.Location = new Point(520, 40);
            txtName.Name = "txtName";
            txtName.Size = new Size(248, 23);
            txtName.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(800, 200);
            label5.Name = "label5";
            label5.Size = new Size(52, 18);
            label5.TabIndex = 5;
            label5.Text = ": آدرس";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(776, 160);
            label4.Name = "label4";
            label4.Size = new Size(85, 18);
            label4.TabIndex = 4;
            label4.Text = ": مدیر آژانس";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(768, 40);
            label1.Name = "label1";
            label1.Size = new Size(82, 19);
            label1.TabIndex = 1;
            label1.Text = ": نام آژانس";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(768, 80);
            label2.Name = "label2";
            label2.Size = new Size(91, 18);
            label2.TabIndex = 2;
            label2.Text = ": شماره تلفن";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(808, 120);
            label3.Name = "label3";
            label3.Size = new Size(47, 18);
            label3.TabIndex = 3;
            label3.Text = ": شهر";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.InactiveCaption;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Dock = DockStyle.Top;
            textBox1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(0, 0);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(858, 27);
            textBox1.TabIndex = 0;
            textBox1.Text = "ثبت / ویرایش آژانس";
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // txtSave
            // 
            txtSave.BackColor = SystemColors.HotTrack;
            txtSave.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSave.Location = new Point(760, 576);
            txtSave.Name = "txtSave";
            txtSave.Size = new Size(81, 35);
            txtSave.TabIndex = 13;
            txtSave.Text = "ذخیره";
            txtSave.UseVisualStyleBackColor = false;
            txtSave.Click += txtSave_Click;
            // 
            // AddAgency
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(881, 618);
            Controls.Add(panel1);
            Controls.Add(txtSave);
            Name = "AddAgency";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddAgency";
            Load += AddAgency_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSalePerson).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button txtSave;
        private ComboBox cmbManager;
        private ComboBox cmbCity;
        private TextBox txtAdrres;
        private TextBox txtTel;
        private TextBox txtName;
        private Label label5;
        private DataGridView dgvSalePerson;
        private Panel panel2;
        private ToolStrip toolStrip1;
        private ToolStripButton btnSalePerson;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn ManagerName;
        private DataGridViewTextBoxColumn NationalCode;
    }
}