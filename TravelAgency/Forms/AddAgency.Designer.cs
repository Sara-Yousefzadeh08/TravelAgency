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
            panel1 = new Panel();
            txtSave = new Button();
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
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(txtSave);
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
            panel1.Size = new Size(527, 294);
            panel1.TabIndex = 0;
       //     panel1.Paint += panel1_Paint;
            // 
            // txtSave
            // 
            txtSave.BackColor = SystemColors.HotTrack;
            txtSave.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSave.Location = new Point(402, 245);
            txtSave.Name = "txtSave";
            txtSave.Size = new Size(81, 35);
            txtSave.TabIndex = 13;
            txtSave.Text = "ذخیره";
            txtSave.UseVisualStyleBackColor = false;
            txtSave.Click += txtSave_Click;
            // 
            // cmbManager
            // 
            cmbManager.FormattingEnabled = true;
            cmbManager.Location = new Point(312, 158);
            cmbManager.Name = "cmbManager";
            cmbManager.Size = new Size(121, 23);
            cmbManager.TabIndex = 12;
            // 
            // cmbCity
            // 
            cmbCity.FormattingEnabled = true;
            cmbCity.Location = new Point(312, 122);
            cmbCity.Name = "cmbCity";
            cmbCity.Size = new Size(121, 23);
            cmbCity.TabIndex = 11;
          //  cmbCity.SelectedIndexChanged += cmbCity_SelectedIndexChanged;
            // 
            // txtAdrres
            // 
            txtAdrres.Location = new Point(82, 196);
            txtAdrres.Multiline = true;
            txtAdrres.Name = "txtAdrres";
            txtAdrres.Size = new Size(351, 43);
            txtAdrres.TabIndex = 10;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(185, 87);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(248, 23);
            txtTel.TabIndex = 7;
            // 
            // txtName
            // 
            txtName.Location = new Point(185, 58);
            txtName.Name = "txtName";
            txtName.Size = new Size(248, 23);
            txtName.TabIndex = 6;
          //  txtName.TextChanged += txtName_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(472, 196);
            label5.Name = "label5";
            label5.Size = new Size(52, 18);
            label5.TabIndex = 5;
            label5.Text = ": آدرس";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(439, 158);
            label4.Name = "label4";
            label4.Size = new Size(85, 18);
            label4.TabIndex = 4;
            label4.Text = ": مدیر آژانس";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(442, 53);
            label1.Name = "label1";
            label1.Size = new Size(82, 19);
            label1.TabIndex = 1;
            label1.Text = ": نام آژانس";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(433, 92);
            label2.Name = "label2";
            label2.Size = new Size(91, 18);
            label2.TabIndex = 2;
            label2.Text = ": شماره تلفن";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(477, 122);
            label3.Name = "label3";
            label3.Size = new Size(47, 18);
            label3.TabIndex = 3;
            label3.Text = ": شهر";
           // label3.Click += label3_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.InactiveCaption;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Dock = DockStyle.Top;
            textBox1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(0, 0);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(525, 27);
            textBox1.TabIndex = 0;
            textBox1.Text = "ثبت / ویرایش آژانس";
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // AddAgency
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(551, 318);
            Controls.Add(panel1);
            Name = "AddAgency";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddAgency";
            Load += AddAgency_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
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
    }
}