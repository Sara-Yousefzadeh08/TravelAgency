namespace TravelAgency
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            panel1 = new Panel();
            btnAgency = new Button();
            btnCity = new Button();
            btnLogin = new Button();
            btnAirLine = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(96, 9);
            label1.Name = "label1";
            label1.Size = new Size(411, 45);
            label1.TabIndex = 0;
            label1.Text = "مدیریت آژانس های هواپیمایی";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.MenuHighlight;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(618, 69);
            panel1.TabIndex = 1;
            // 
            // btnAgency
            // 
            btnAgency.BackColor = SystemColors.ActiveBorder;
            btnAgency.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgency.Location = new Point(228, 141);
            btnAgency.Name = "btnAgency";
            btnAgency.Size = new Size(157, 82);
            btnAgency.TabIndex = 2;
            btnAgency.Text = "آژانس ها";
            btnAgency.UseVisualStyleBackColor = false;
            btnAgency.Click += btnAgency_Click;
            // 
            // btnCity
            // 
            btnCity.BackColor = SystemColors.ActiveBorder;
            btnCity.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCity.Location = new Point(426, 142);
            btnCity.Name = "btnCity";
            btnCity.Size = new Size(163, 82);
            btnCity.TabIndex = 3;
            btnCity.Text = "شهر ها";
            btnCity.UseVisualStyleBackColor = false;
            btnCity.Click += btnCity_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.ActiveBorder;
            btnLogin.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(477, 247);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(112, 41);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "ورود";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // btnAirLine
            // 
            btnAirLine.BackColor = SystemColors.ActiveBorder;
            btnAirLine.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAirLine.Location = new Point(31, 142);
            btnAirLine.Name = "btnAirLine";
            btnAirLine.Size = new Size(157, 82);
            btnAirLine.TabIndex = 7;
            btnAirLine.Text = "ایرلاین ها";
            btnAirLine.UseVisualStyleBackColor = false;
            btnAirLine.Click += btnAirLine_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(618, 324);
            Controls.Add(btnAirLine);
            Controls.Add(btnLogin);
            Controls.Add(btnCity);
            Controls.Add(btnAgency);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Button btnAgency;
        private Button btnCity;
        private Button button3;
        private Button btnPerson;
        private Button btnLogin;
        private Button button1;
        private Button btnAirLine;
    }
}
