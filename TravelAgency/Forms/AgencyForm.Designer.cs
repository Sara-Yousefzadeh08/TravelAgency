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
            btnadd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnReport = new Button();
            panel1 = new Panel();
            dgvAgency = new DataGridView();
            txtSearch = new TextBox();
            label1 = new Label();
            textBox1 = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAgency).BeginInit();
            SuspendLayout();
            // 
            // btnadd
            // 
            btnadd.BackColor = SystemColors.ActiveBorder;
            btnadd.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnadd.Location = new Point(377, 54);
            btnadd.Name = "btnadd";
            btnadd.Size = new Size(108, 41);
            btnadd.TabIndex = 0;
            btnadd.Text = "افزودن";
            btnadd.UseVisualStyleBackColor = false;
            btnadd.Click += btnadd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = SystemColors.ActiveBorder;
            btnEdit.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(263, 54);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(97, 41);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "ویرایش";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.ActiveBorder;
            btnDelete.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(141, 54);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 41);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnReport
            // 
            btnReport.BackColor = SystemColors.ActiveBorder;
            btnReport.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReport.Location = new Point(18, 54);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(96, 41);
            btnReport.TabIndex = 3;
            btnReport.Text = "گزارش";
            btnReport.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.Controls.Add(dgvAgency);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(btnadd);
            panel1.Controls.Add(btnReport);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnEdit);
            panel1.Location = new Point(22, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(502, 316);
            panel1.TabIndex = 5;
            // 
            // dgvAgency
            // 
            dgvAgency.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAgency.Location = new Point(18, 143);
            dgvAgency.Name = "dgvAgency";
            dgvAgency.Size = new Size(467, 154);
            dgvAgency.TabIndex = 8;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(18, 114);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(382, 23);
            txtSearch.TabIndex = 7;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(406, 114);
            label1.Name = "label1";
            label1.Size = new Size(96, 18);
            label1.TabIndex = 6;
            label1.Text = ": جست و جو ";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.InactiveCaption;
            textBox1.Dock = DockStyle.Top;
            textBox1.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(0, 0);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(502, 30);
            textBox1.TabIndex = 5;
            textBox1.Text = "مدیریت آژانس ها";
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // AgencyForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(536, 340);
            Controls.Add(panel1);
            Name = "AgencyForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AgencyForm";
            Load += AgencyForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAgency).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnadd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnReport;
        private Panel panel1;
        private TextBox textBox1;
        private DataGridView dgvAgency;
        private TextBox txtSearch;
        private Label label1;
    }
}