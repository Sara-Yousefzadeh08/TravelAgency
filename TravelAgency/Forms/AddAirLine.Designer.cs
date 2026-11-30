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
            txtTel = new TextBox();
            txtCode = new TextBox();
            txtName = new TextBox();
            label2 = new Label();
            label1 = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            label3 = new Label();
            button1 = new Button();
            cmbSalePerson = new ComboBox();
            cmbManager = new ComboBox();
            SuspendLayout();
            // 
            // txtTel
            // 
            txtTel.Location = new Point(199, 133);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(100, 23);
            txtTel.TabIndex = 23;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(199, 104);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(100, 23);
            txtCode.TabIndex = 22;
            // 
            // txtName
            // 
            txtName.Location = new Point(199, 72);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(304, 103);
            label2.Name = "label2";
            label2.Size = new Size(112, 19);
            label2.TabIndex = 17;
            label2.Text = ": کد دو حرفی  ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(304, 76);
            label1.Name = "label1";
            label1.Size = new Size(94, 19);
            label1.TabIndex = 16;
            label1.Text = " : نام ایرلاین ";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButton1.Location = new Point(256, 25);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(148, 23);
            radioButton1.TabIndex = 14;
            radioButton1.TabStop = true;
            radioButton1.Text = "داخلی(Domestic)";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButton2.Location = new Point(72, 25);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(178, 23);
            radioButton2.TabIndex = 15;
            radioButton2.TabStop = true;
            radioButton2.Text = "خارجی(International)";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(305, 133);
            label3.Name = "label3";
            label3.Size = new Size(105, 19);
            label3.TabIndex = 18;
            label3.Text = ": شماره تلفن ";
            // 
            // button1
            // 
            button1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(16, 149);
            button1.Name = "button1";
            button1.Size = new Size(100, 41);
            button1.TabIndex = 26;
            button1.Text = "Save";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // cmbSalePerson
            // 
            cmbSalePerson.FormattingEnabled = true;
            cmbSalePerson.Location = new Point(12, 104);
            cmbSalePerson.Name = "cmbSalePerson";
            cmbSalePerson.Size = new Size(121, 23);
            cmbSalePerson.TabIndex = 27;
            // 
            // cmbManager
            // 
            cmbManager.FormattingEnabled = true;
            cmbManager.Location = new Point(12, 72);
            cmbManager.Name = "cmbManager";
            cmbManager.Size = new Size(121, 23);
            cmbManager.TabIndex = 28;
            // 
            // AddAirLine
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(418, 202);
            Controls.Add(cmbManager);
            Controls.Add(cmbSalePerson);
            Controls.Add(button1);
            Controls.Add(txtTel);
            Controls.Add(txtCode);
            Controls.Add(txtName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(radioButton1);
            Controls.Add(radioButton2);
            Name = "AddAirLine";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddAirLine";
            Click += AddAirLine_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtTel;
        private TextBox txtCode;
        private TextBox txtName;
        private Label label2;
        private Label label1;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private Label label3;
        private Button button1;
        private ComboBox cmbSalePerson;
        private ComboBox cmbManager;
    }
}