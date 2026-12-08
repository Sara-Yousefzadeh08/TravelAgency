namespace TravelAgency
{
    partial class CityForm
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
            dgvCities = new DataGridView();
            CityNamee = new DataGridViewTextBoxColumn();
            AbbrCode = new DataGridViewTextBoxColumn();
            txtCode = new TextBox();
            txtName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            toolStrip1 = new ToolStrip();
            txtSearch = new ToolStripTextBox();
            btnAdd = new ToolStripButton();
            btnEdit = new ToolStripButton();
            btnDelete = new ToolStripButton();
            toolStripLabel2 = new ToolStripLabel();
            ((System.ComponentModel.ISupportInitialize)dgvCities).BeginInit();
            panel1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCities
            // 
            dgvCities.AllowUserToAddRows = false;
            dgvCities.AllowUserToDeleteRows = false;
            dgvCities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCities.Columns.AddRange(new DataGridViewColumn[] { CityNamee, AbbrCode });
            dgvCities.ImeMode = ImeMode.Hiragana;
            dgvCities.Location = new Point(8, 64);
            dgvCities.MultiSelect = false;
            dgvCities.Name = "dgvCities";
            dgvCities.RightToLeft = RightToLeft.Yes;
            dgvCities.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCities.Size = new Size(848, 480);
            dgvCities.TabIndex = 0;
            dgvCities.CellClick += dgvCities_CellClick;
            // 
            // CityNamee
            // 
            CityNamee.DataPropertyName = "Name";
            CityNamee.HeaderText = "نام";
            CityNamee.Name = "CityNamee";
            // 
            // AbbrCode
            // 
            AbbrCode.DataPropertyName = "AbbrCode";
            AbbrCode.HeaderText = "کد شهر";
            AbbrCode.Name = "AbbrCode";
            // 
            // txtCode
            // 
            txtCode.Location = new Point(480, 32);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(100, 23);
            txtCode.TabIndex = 1;
            txtCode.Click += txtCode_Click;
            txtCode.TextChanged += txtCode_TextChanged;
            txtCode.KeyPress += txtCode_KeyPress;
            // 
            // txtName
            // 
            txtName.Location = new Point(688, 32);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 2;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(792, 32);
            label1.Name = "label1";
            label1.Size = new Size(74, 18);
            label1.TabIndex = 3;
            label1.Text = ": نام شهر ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(584, 32);
            label2.Name = "label2";
            label2.Size = new Size(92, 18);
            label2.TabIndex = 4;
            label2.Text = ": کد اختصاری";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gainsboro;
            panel1.Controls.Add(toolStrip1);
            panel1.Controls.Add(txtName);
            panel1.Controls.Add(dgvCities);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtCode);
            panel1.Location = new Point(8, 8);
            panel1.Name = "panel1";
            panel1.Size = new Size(864, 552);
            panel1.TabIndex = 10;
            panel1.Paint += panel1_Paint;
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = Color.Silver;
            toolStrip1.Items.AddRange(new ToolStripItem[] { txtSearch, btnAdd, btnEdit, btnDelete, toolStripLabel2 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.RightToLeft = RightToLeft.Yes;
            toolStrip1.Size = new Size(864, 26);
            toolStrip1.TabIndex = 10;
            toolStrip1.Text = "toolStrip1";
            // 
            // txtSearch
            // 
            txtSearch.Alignment = ToolStripItemAlignment.Right;
            txtSearch.AutoSize = false;
            txtSearch.BackColor = SystemColors.Control;
            txtSearch.Margin = new Padding(7, 0, 1, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(250, 26);
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Image = Properties.Resources.plus;
            btnAdd.ImageTransparentColor = Color.Magenta;
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(72, 23);
            btnAdd.Text = "افزودن";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEdit.Image = Properties.Resources.update;
            btnEdit.ImageTransparentColor = Color.Magenta;
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(76, 23);
            btnEdit.Text = "ویرایش";
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Image = Properties.Resources.delete;
            btnDelete.ImageTransparentColor = Color.Magenta;
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(63, 23);
            btnDelete.Text = "حذف";
            btnDelete.Click += btnDelete_Click;
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Alignment = ToolStripItemAlignment.Right;
            toolStripLabel2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(71, 23);
            toolStripLabel2.Text = " جستجو :";
            // 
            // CityForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(881, 574);
            Controls.Add(panel1);
            Name = "CityForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CityForm";
            Load += CityForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCities).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCities;
        private TextBox txtCode;
        private TextBox txtName;
        private Label label1;
        private Label label2;
        private Panel panel1;
        private ToolStrip toolStrip1;
        private ToolStripButton btnAdd;
        private ToolStripButton btnEdit;
        private ToolStripButton btnDelete;
        private ToolStripTextBox txtSearch;
        private ToolStripLabel toolStripLabel2;
        private DataGridViewTextBoxColumn CityNamee;
        private DataGridViewTextBoxColumn AbbrCode;
    }
}