namespace TravelAgency.Forms
{
    partial class PersonFormAddEdite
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
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            txtName = new TextBox();
            txtFamilly = new TextBox();
            txtNationalCode = new TextBox();
            btnSave = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(339, 42);
            label1.Name = "label1";
            label1.Size = new Size(36, 16);
            label1.TabIndex = 0;
            label1.Text = ": نام ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(277, 84);
            label2.Name = "label2";
            label2.Size = new Size(98, 18);
            label2.TabIndex = 1;
            label2.Text = ": نام خانوادگی";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(307, 119);
            label4.Name = "label4";
            label4.Size = new Size(71, 18);
            label4.TabIndex = 3;
            label4.Text = ": کد ملی ";
            // 
            // txtName
            // 
            txtName.Location = new Point(95, 42);
            txtName.Margin = new Padding(3, 4, 3, 4);
            txtName.Name = "txtName";
            txtName.Size = new Size(174, 26);
            txtName.TabIndex = 4;
            // 
            // txtFamilly
            // 
            txtFamilly.Location = new Point(95, 76);
            txtFamilly.Margin = new Padding(3, 4, 3, 4);
            txtFamilly.Name = "txtFamilly";
            txtFamilly.Size = new Size(174, 26);
            txtFamilly.TabIndex = 5;
            // 
            // txtNationalCode
            // 
            txtNationalCode.Location = new Point(95, 116);
            txtNationalCode.Margin = new Padding(3, 4, 3, 4);
            txtNationalCode.Name = "txtNationalCode";
            txtNationalCode.Size = new Size(174, 26);
            txtNationalCode.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.Highlight;
            btnSave.Location = new Point(241, 150);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(86, 37);
            btnSave.TabIndex = 8;
            btnSave.Text = "ذخیره";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // PersonFormAddEdite
            // 
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(390, 194);
            Controls.Add(btnSave);
            Controls.Add(txtNationalCode);
            Controls.Add(txtFamilly);
            Controls.Add(txtName);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "PersonFormAddEdite";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "افزودن شخص جدید";
            Load += PersonFormAddEdite_Load;
            Click += btnSave_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label4;
        private TextBox txtName;
        private TextBox txtFamilly;
        private TextBox txtNationalCode;
        private Button btnSave;
    }
}