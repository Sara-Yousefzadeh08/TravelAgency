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
            btnReport = new Button();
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
            dgvCities.Location = new Point(0, 114);
            dgvCities.MultiSelect = false;
            dgvCities.Name = "dgvCities";
            dgvCities.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCities.Size = new Size(633, 189);
            dgvCities.TabIndex = 0;
            dgvCities.CellClick += dgvCities_CellClick;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(423, 70);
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
            label1.Location = new Point(529, 22);
            label1.Name = "label1";
            label1.Size = new Size(74, 18);
            label1.TabIndex = 3;
            label1.Text = ": نام شهر ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(529, 70);
            label2.Name = "label2";
            label2.Size = new Size(92, 18);
            label2.TabIndex = 4;
            label2.Text = ": کد اختصاری";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.ControlLight;
            btnAdd.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(74, 6);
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
            btnUpdate.Location = new Point(252, 6);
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
            btnDelete.Location = new Point(74, 59);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(129, 43);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnReport
            // 
            btnReport.BackColor = SystemColors.ControlLight;
            btnReport.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReport.Location = new Point(252, 59);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(120, 43);
            btnReport.TabIndex = 8;
            btnReport.Text = "گزارش";
            btnReport.UseVisualStyleBackColor = false;
            // 
            // CityForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(633, 303);
            Controls.Add(btnReport);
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
        private Button btnReport;
    }
}