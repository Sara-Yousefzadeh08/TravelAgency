using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TravelAgency.Data;

namespace TravelAgency.Forms
{
    public partial class AirlineForm : Form
    {
        private readonly TravelContext _context;
        public AirlineForm()
        {
            InitializeComponent();
            _context = new TravelContext();

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoadAirlines()
        {
            dgvAirLine.DataSource = _context.AirLines
                .Include(a => a.Manager)
                .Select(a => new
                {
                    a.Id,
                    نام_ایرلاین = a.Name,
                    کد_یاتا = a.IataCode,
                    تلفن = a.Tel,
                    مدیر = a.Manager == null ? "بدون مدیر" : a.Manager.FirstName + " " + a.Manager.LastName,
                    داخلی = a.IsDom
                })
                .ToList();

            dgvAirLine.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        public void AirlineForm_Load(object sender, EventArgs e)
        {
            LoadAirlines();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddAirLine add = new AddAirLine();
            add.ShowDialog();
            dgvAirLine.DataSource = _context.AirLines.ToList();
            LoadAirlines();


        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            dgvAirLine.DataSource = _context.AirLines
                .Include(a => a.Manager)
                .Where(a => a.Name.Contains(search) || a.IataCode.Contains(search)) // فیلتر بر اساس نام یا کد یاتا
                .Select(a => new
                {
                    a.Id,
                    نام_ایرلاین = a.Name,
                    کد_یاتا = a.IataCode,
                    تلفن = a.Tel,
                    مدیر = a.Manager == null ? "بدون مدیر" : a.Manager.FirstName + " " + a.Manager.LastName
                })
                .ToList();

            dgvAirLine.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvAirLine.CurrentRow == null)
            {
                MessageBox.Show("لطفاً یک ایرلاین را از جدول انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var airlineId = (Guid)dgvAirLine.CurrentRow.Cells["Id"].Value;
            var editForm = new AddAirLine();

            editForm.SelectedAirlineId = airlineId;

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadAirlines();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvAirLine.CurrentRow == null)
            {
                MessageBox.Show("اول یک ایرلاین از جدول انتخاب کن.");
                return;
            }
            Guid airlineId = Guid.Parse(
                dgvAirLine.CurrentRow.Cells["Id"].Value.ToString()
            );

            var result = MessageBox.Show(
                "از حذف این ایرلاین مطمئنی؟",
                "تأیید حذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            var airline = _context.AirLines.Find(airlineId);

            if (airline == null)
            {
                MessageBox.Show("ایرلاین پیدا نشد.");
                return;
            }

            _context.AirLines.Remove(airline);
            _context.SaveChanges();

            LoadAirlines();

            MessageBox.Show("ایرلاین حذف شد.");
        }
    }

}