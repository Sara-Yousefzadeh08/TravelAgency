namespace TravelAgency.Forms
{
    partial class PersonForm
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
            btnReport = new Button();
            btnDelete = new Button();
            btnEdite = new Button();
            btnAdd = new Button();
            dgvPersons = new DataGridView();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvPersons).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnReport
            // 
            btnReport.Location = new Point(36, 37);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(68, 31);
            btnReport.TabIndex = 0;
            btnReport.Text = "گزارش";
            btnReport.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(123, 37);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(70, 31);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnEdite
            // 
            btnEdite.Location = new Point(221, 37);
            btnEdite.Name = "btnEdite";
            btnEdite.Size = new Size(74, 33);
            btnEdite.TabIndex = 2;
            btnEdite.Text = "ویرایش";
            btnEdite.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(317, 37);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 33);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "افزودن";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // dgvPersons
            // 
            dgvPersons.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersons.Location = new Point(17, 89);
            dgvPersons.Name = "dgvPersons";
            dgvPersons.Size = new Size(391, 151);
            dgvPersons.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnReport);
            groupBox1.Controls.Add(dgvPersons);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(btnEdite);
            groupBox1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(21, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.RightToLeft = RightToLeft.Yes;
            groupBox1.Size = new Size(425, 255);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "لیست اشخاص";
            // 
            // PersonForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(458, 279);
            Controls.Add(groupBox1);
            Name = "PersonForm";
            Text = "PersonForm";
            Load += PersonForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPersons).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnReport;
        private Button btnDelete;
        private Button btnEdite;
        private Button btnAdd;
        private DataGridView dgvPersons;
        private GroupBox groupBox1;
    }
}