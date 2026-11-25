using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TravelAgency.Data;
using TravelAgency.Model;

namespace TravelAgency
{
    public partial class CityForm : Form
    {
        private readonly TravelContext _context;
        public CityForm(TravelContext context)
        {
            InitializeComponent();
            _context = new TravelContext();
        }

        //public CityForm(TravelContext context)
        //{
        //    _context=context;
        //}

        private void btnAdd_Click(object sender, EventArgs e)
        {

            var name = txtName.Text.Trim();
            var code = txtCode.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("لطفا نام شهر را وارد کنید", "خطا", MessageBoxButtons.OK);
                return;
            }

            var newcity = new City()
            {
                Name = txtName.Text,
                AbbrCode = txtCode.Text

            };
            _context.Cities.Add(newcity);
            _context.SaveChanges();
            dgvCities.DataSource = _context.Cities.ToList();
            txtName.Clear();
            txtCode.Clear();
        }

        private void CityForm_Load(object sender, EventArgs e)
        {

            dgvCities.DataSource = _context.Cities.ToList();
            dgvCities.Columns["Id"].Visible = false;
            //dgvCities.Columns["Name"].HeaderText = "نام شهر";
            //dgvCities.Columns["AbbrCode"].HeaderText = "کد اختصاری";
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCities.CurrentRow == null)
            {
                MessageBox.Show("لطفا یک سطر را انتخاب کنید", "خطا", MessageBoxButtons.OK);
                return;
            }

            var id = (Guid)dgvCities.CurrentRow.Cells[0].Value;
            var city = _context.Cities.Find(id);
            if (city != null)
            {
                city.Name = txtName.Text.Trim();
                city.AbbrCode = txtCode.Text.Trim();
                _context.SaveChanges();
                dgvCities.DataSource = _context.Cities.ToList();
                MessageBox.Show("ویرایش انجام شد");
            }


        }

        private void dgvCities_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
