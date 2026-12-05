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
            txtCode = new TextBox();
            txtName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            label3 = new Label();
            txtSearch = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvCities).BeginInit();
            SuspendLayout();
            // 
            // dgvCities
            // 
            dgvCities.AllowUserToAddRows = false;
            dgvCities.AllowUserToDeleteRows = false;
            dgvCities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCities.Dock = DockStyle.Bottom;
            dgvCities.ImeMode = ImeMode.Hiragana;
            dgvCities.Location = new Point(0, 136);
            dgvCities.MultiSelect = false;
            dgvCities.Name = "dgvCities";
            dgvCities.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCities.Size = new Size(633, 167);
            dgvCities.TabIndex = 0;
            dgvCities.CellClick += dgvCities_CellClick;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(424, 64);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(100, 23);
            txtCode.TabIndex = 1;
            // 
            // txtName
            // 
            txtName.Location = new Point(423, 22);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(560, 24);
            label1.Name = "label1";
            label1.Size = new Size(74, 18);
            label1.TabIndex = 3;
            label1.Text = ": نام شهر ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(536, 64);
            label2.Name = "label2";
            label2.Size = new Size(92, 18);
            label2.TabIndex = 4;
            label2.Text = ": کد اختصاری";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.ControlLight;
            btnAdd.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(144, 32);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(129, 47);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "افزودن";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.ControlLight;
            btnUpdate.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(280, 32);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 47);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "ویرایش";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.ControlLight;
            btnDelete.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(8, 32);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(129, 43);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(560, 104);
            label3.Name = "label3";
            label3.Size = new Size(66, 18);
            label3.TabIndex = 8;
            label3.Text = ": جستجو";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(264, 104);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(260, 23);
            txtSearch.TabIndex = 9;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // CityForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(633, 303);
            Controls.Add(txtSearch);
            Controls.Add(label3);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(txtCode);
            Controls.Add(dgvCities);
            Name = "CityForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CityForm";
            Load += CityForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCities).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCities;
        private TextBox txtCode;
        private TextBox txtName;
        private Label label1;
        private Label label2;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label3;
        private TextBox txtSearch;
    }
}