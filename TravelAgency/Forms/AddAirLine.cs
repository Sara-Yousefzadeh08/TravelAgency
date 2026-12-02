using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TravelAgency.Data;
using TravelAgency.Model;
using System.Linq;

namespace TravelAgency.Forms
{
    public partial class AddAirLine : Form
    {
        private readonly TravelContext _context;


        public Guid SelectedAirlineId = Guid.Empty;

        public AddAirLine()
        {
            InitializeComponent();
            _context = new TravelContext();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            PersonFormAddEdite manageradd = new PersonFormAddEdite();
            if (manageradd.ShowDialog() == DialogResult.OK)
            {
                LoadManagersToComboBox();
                cmbManager.SelectedIndex = cmbManager.Items.Count - 1;
            }

        }

        private void AddAirLine_Load(object sender, EventArgs e)
        {
            LoadManagersToComboBox();
            LoadSalesPersonsToGrid();

            if (SelectedAirlineId != Guid.Empty)
            {
                var airline = _context.AirLines.Find(SelectedAirlineId);
                if (airline != null)
                {
                    txtName.Text = airline.Name;
                    txtCode.Text = airline.IataCode;
                    txtTel.Text = airline.Tel;

                  
                    if (airline.ManagerId.HasValue)
                    {
                        cmbManager.SelectedValue = airline.ManagerId.Value;
                    }
                    else
                    {
                        cmbManager.SelectedIndex = -1; 
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PersonFormAddEdite frm = new PersonFormAddEdite();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadSalesPersonsToGrid();
            }
        }
        private void LoadManagersToComboBox()
        {
            var persons = _context.Persons.ToList();

            cmbManager.DataSource = persons.Select(p => new
            {
                p.Id,
                FullName = p.FirstName + " " + p.LastName
            }).ToList();

            cmbManager.DisplayMember = "FullName";
            cmbManager.ValueMember = "Id";
        }
        private void LoadSalesPersonsToGrid()
        {
            Guid? selectedManagerId = null;
            if (cmbManager.SelectedValue != null && Guid.TryParse(cmbManager.SelectedValue.ToString(), out Guid mId))
            {
                selectedManagerId = mId;
            }

            dgvSalePerson.DataSource = _context.Persons
                .Where(p => selectedManagerId == null || p.Id != selectedManagerId.Value)
                .Select(p => new
                {
                    p.Id,
                    نام = p.FirstName,
                    نام_خانوادگی = p.LastName,
                    کد_ملی = p.NationalNo
                }).ToList();
            dgvSalePerson.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void cmbManager_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSalesPersonsToGrid();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Guid? selectedManagerId = null;
            if (cmbManager.SelectedValue != null && Guid.TryParse(cmbManager.SelectedValue.ToString(), out Guid mId))
            {
                selectedManagerId = mId;
            }
            bool isDomestic = !rdiodom.Checked;


            if (SelectedAirlineId != Guid.Empty)
            {
                var existingAirline = _context.AirLines.Find(SelectedAirlineId);
                if (existingAirline != null)
                {
                    existingAirline.Name = txtName.Text.Trim();
                    existingAirline.IataCode = txtCode.Text.Trim();
                    existingAirline.Tel = txtTel.Text.Trim();
                    existingAirline.ManagerId = selectedManagerId;
                    existingAirline.IsDom = isDomestic;
                }
            }
            else
            {
                AirLine newAirline = new AirLine
                {
                    Id = Guid.NewGuid(),
                    Name = txtName.Text.Trim(),
                    IataCode = txtCode.Text.Trim(),
                    Tel = txtTel.Text.Trim(),
                    ManagerId = selectedManagerId,
                    IsDom = rdiodom.Checked
                };
                _context.AirLines.Add(newAirline);
            }

            _context.SaveChanges();

            MessageBox.Show("اطلاعات با موفقیت ذخیره شد.", "ثبت موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}

