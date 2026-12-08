namespace TravelAgency.Forms
{
    partial class AgencyForm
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
            panel1 = new Panel();
            toolStrip1 = new ToolStrip();
            btn = new ToolStripButton();
            toolStripButton2 = new ToolStripButton();
            toolStripButton3 = new ToolStripButton();
            txtseearch = new ToolStripTextBox();
            toolStripLabel1 = new ToolStripLabel();
            dgvAgency = new DataGridView();
            textBox1 = new TextBox();
            Id = new DataGridViewTextBoxColumn();
            NameAgency = new DataGridViewTextBoxColumn();
            CityName = new DataGridViewTextBoxColumn();
            Mnager = new DataGridViewTextBoxColumn();
            AirlineAccontManager = new DataGridViewTextBoxColumn();
            Tel = new DataGridViewTextBoxColumn();
            Address = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAgency).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DimGray;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(toolStrip1);
            panel1.Controls.Add(dgvAgency);
            panel1.Controls.Add(textBox1);
            panel1.Location = new Point(8, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(864, 548);
            panel1.TabIndex = 5;
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = Color.Gainsboro;
            toolStrip1.Items.AddRange(new ToolStripItem[] { btn, toolStripButton2, toolStripButton3, txtseearch, toolStripLabel1 });
            toolStrip1.Location = new Point(0, 30);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.RightToLeft = RightToLeft.Yes;
            toolStrip1.Size = new Size(862, 26);
            toolStrip1.TabIndex = 9;
            toolStrip1.Text = "toolStrip1";
            // 
            // btn
            // 
            btn.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn.Image = Properties.Resources.plus;
            btn.ImageTransparentColor = Color.Magenta;
            btn.Name = "btn";
            btn.Size = new Size(72, 23);
            btn.Text = "افزودن";
            btn.Click += btn_Click;
            // 
            // toolStripButton2
            // 
            toolStripButton2.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripButton2.Image = Properties.Resources.update;
            toolStripButton2.ImageTransparentColor = Color.Magenta;
            toolStripButton2.Name = "toolStripButton2";
            toolStripButton2.Size = new Size(76, 23);
            toolStripButton2.Text = "ویرایش";
            toolStripButton2.Click += toolStripButton2_Click;
            // 
            // toolStripButton3
            // 
            toolStripButton3.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripButton3.Image = Properties.Resources.delete;
            toolStripButton3.ImageTransparentColor = Color.Magenta;
            toolStripButton3.Name = "toolStripButton3";
            toolStripButton3.Size = new Size(63, 23);
            toolStripButton3.Text = "حذف";
            toolStripButton3.Click += toolStripButton3_Click;
            // 
            // txtseearch
            // 
            txtseearch.Alignment = ToolStripItemAlignment.Right;
            txtseearch.Name = "txtseearch";
            txtseearch.Size = new Size(250, 26);
            txtseearch.TextChanged += txtseearch_TextChanged;
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Alignment = ToolStripItemAlignment.Right;
            toolStripLabel1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(66, 23);
            toolStripLabel1.Text = "جستجو :";
            // 
            // dgvAgency
            // 
            dgvAgency.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAgency.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAgency.Columns.AddRange(new DataGridViewColumn[] { Id, NameAgency, CityName, Mnager, AirlineAccontManager, Tel, Address });
            dgvAgency.Location = new Point(8, 64);
            dgvAgency.Name = "dgvAgency";
            dgvAgency.RightToLeft = RightToLeft.Yes;
            dgvAgency.Size = new Size(848, 472);
            dgvAgency.TabIndex = 8;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.InactiveCaption;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Dock = DockStyle.Top;
            textBox1.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(0, 0);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(862, 30);
            textBox1.TabIndex = 5;
            textBox1.Text = "مدیریت آژانس ها";
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id";
            Id.Name = "Id";
            // 
            // NameAgency
            // 
            NameAgency.DataPropertyName = "Name";
            NameAgency.HeaderText = "نام";
            NameAgency.Name = "NameAgency";
            // 
            // CityName
            // 
            CityName.DataPropertyName = "City";
            CityName.HeaderText = "نام شهر";
            CityName.Name = "CityName";
            // 
            // Mnager
            // 
            Mnager.DataPropertyName = "Manager";
            Mnager.HeaderText = "مدیر";
            Mnager.Name = "Mnager";
            // 
            // AirlineAccontManager
            // 
            AirlineAccontManager.DataPropertyName = "SalesPerson";
            AirlineAccontManager.HeaderText = "کارشناس فروش";
            AirlineAccontManager.Name = "AirlineAccontManager";
            // 
            // Tel
            // 
            Tel.DataPropertyName = "Tel";
            Tel.HeaderText = "تلفن";
            Tel.Name = "Tel";
            // 
            // Address
            // 
            Address.DataPropertyName = "Address";
            Address.HeaderText = "آدرس";
            Address.Name = "Address";
            // 
            // AgencyForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(881, 574);
            Controls.Add(panel1);
            Name = "AgencyForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AgencyForm";
            Load += AgencyForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAgency).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private TextBox textBox1;
        private DataGridView dgvAgency;
        private ToolStrip toolStrip1;
        private ToolStripButton btn;
        private ToolStripButton toolStripButton2;
        private ToolStripButton toolStripButton3;
        private ToolStripTextBox txtSearch;
        private ToolStripTextBox txtseearch;
        private ToolStripLabel toolStripLabel1;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn NameAgency;
        private DataGridViewTextBoxColumn CityName;
        private DataGridViewTextBoxColumn Mnager;
        private DataGridViewTextBoxColumn AirlineAccontManager;
        private DataGridViewTextBoxColumn Tel;
        private DataGridViewTextBoxColumn Address;
    }
}