namespace TravelAgency.Forms
{
    partial class AirlineForm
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
            dgvAirLine = new DataGridView();
            panel2 = new Panel();
            toolStrip1 = new ToolStrip();
            toolStripButton1 = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripButton2 = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            toolStripButton3 = new ToolStripButton();
            txtSearch = new ToolStripTextBox();
            lblSearch = new ToolStripLabel();
            Id = new DataGridViewTextBoxColumn();
            AirLineName = new DataGridViewTextBoxColumn();
            IataCode = new DataGridViewTextBoxColumn();
            Tel = new DataGridViewTextBoxColumn();
            Manager = new DataGridViewTextBoxColumn();
            IsDom = new DataGridViewTextBoxColumn();
            SalePerson = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvAirLine).BeginInit();
            panel2.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvAirLine
            // 
            dgvAirLine.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAirLine.Columns.AddRange(new DataGridViewColumn[] { Id, AirLineName, IataCode, Tel, Manager, IsDom, SalePerson });
            dgvAirLine.Location = new Point(8, 32);
            dgvAirLine.MultiSelect = false;
            dgvAirLine.Name = "dgvAirLine";
            dgvAirLine.ReadOnly = true;
            dgvAirLine.RightToLeft = RightToLeft.Yes;
            dgvAirLine.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAirLine.Size = new Size(848, 517);
            dgvAirLine.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(toolStrip1);
            panel2.Controls.Add(dgvAirLine);
            panel2.Location = new Point(8, 8);
            panel2.Name = "panel2";
            panel2.Size = new Size(864, 560);
            panel2.TabIndex = 2;
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = Color.Gainsboro;
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton1, toolStripSeparator1, toolStripButton2, toolStripSeparator2, toolStripButton3, txtSearch, lblSearch });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.RightToLeft = RightToLeft.Yes;
            toolStrip1.Size = new Size(862, 28);
            toolStrip1.TabIndex = 17;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            toolStripButton1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripButton1.Image = Properties.Resources.plus;
            toolStripButton1.ImageAlign = ContentAlignment.MiddleLeft;
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(75, 25);
            toolStripButton1.Text = "افزودن";
            toolStripButton1.Click += toolStripButtonNew_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 28);
            // 
            // toolStripButton2
            // 
            toolStripButton2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripButton2.Image = Properties.Resources.update;
            toolStripButton2.ImageTransparentColor = Color.Magenta;
            toolStripButton2.Name = "toolStripButton2";
            toolStripButton2.Size = new Size(78, 25);
            toolStripButton2.Text = "ویرایش";
            toolStripButton2.Click += toolStripButtonEdit_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.AccessibleRole = AccessibleRole.Separator;
            toolStripSeparator2.BackColor = Color.Black;
            toolStripSeparator2.ForeColor = Color.Black;
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 28);
            // 
            // toolStripButton3
            // 
            toolStripButton3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripButton3.Image = Properties.Resources.delete;
            toolStripButton3.ImageTransparentColor = Color.Magenta;
            toolStripButton3.Name = "toolStripButton3";
            toolStripButton3.Size = new Size(63, 25);
            toolStripButton3.Text = "حذف";
            toolStripButton3.Click += toolStripButtonDelete_Click;
            // 
            // txtSearch
            // 
            txtSearch.Alignment = ToolStripItemAlignment.Right;
            txtSearch.BackColor = SystemColors.Control;
            txtSearch.Margin = new Padding(9, 0, 1, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(250, 28);
            txtSearch.Click += txtSearch_Click;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.Alignment = ToolStripItemAlignment.Right;
            lblSearch.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(52, 25);
            lblSearch.Text = "جستجو: ";
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.ReadOnly = true;
            Id.Visible = false;
            // 
            // AirLineName
            // 
            AirLineName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            AirLineName.DataPropertyName = "Name";
            AirLineName.HeaderText = "نام";
            AirLineName.Name = "AirLineName";
            AirLineName.ReadOnly = true;
            // 
            // IataCode
            // 
            IataCode.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            IataCode.DataPropertyName = "IataCode";
            IataCode.HeaderText = "کد یاتا";
            IataCode.Name = "IataCode";
            IataCode.ReadOnly = true;
            // 
            // Tel
            // 
            Tel.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Tel.DataPropertyName = "Tel";
            Tel.HeaderText = "تلفن";
            Tel.Name = "Tel";
            Tel.ReadOnly = true;
            // 
            // Manager
            // 
            Manager.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Manager.DataPropertyName = "FullName";
            Manager.HeaderText = "مدیر";
            Manager.Name = "Manager";
            Manager.ReadOnly = true;
            // 
            // IsDom
            // 
            IsDom.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            IsDom.DataPropertyName = "IsDomDesc";
            IsDom.HeaderText = "داخلی/خارجی";
            IsDom.Name = "IsDom";
            IsDom.ReadOnly = true;
            // 
            // SalePerson
            // 
            SalePerson.DataPropertyName = "SalePerson";
            SalePerson.HeaderText = "کارشناس فروش";
            SalePerson.Name = "SalePerson";
            SalePerson.ReadOnly = true;
            // 
            // AirlineForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(881, 574);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AirlineForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ایرلاین";
            Load += AirlineForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAirLine).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dgvAirLine;
        private Panel panel2;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton toolStripButton2;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton toolStripButton3;
        private ToolStripTextBox txtSearch;
        private ToolStripLabel lblSearch;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn AirLineName;
        private DataGridViewTextBoxColumn IataCode;
        private DataGridViewTextBoxColumn Tel;
        private DataGridViewTextBoxColumn Manager;
        private DataGridViewTextBoxColumn IsDom;
        private DataGridViewTextBoxColumn SalePerson;
    }
}