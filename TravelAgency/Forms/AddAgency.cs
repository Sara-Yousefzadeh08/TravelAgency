using Microsoft.EntityFrameworkCore;
using TravelAgency.Data;
using TravelAgency.Model;

namespace TravelAgency.Forms
{
    public partial class AddAgency : Form
    {
        private readonly TravelContext _context;
        [System.ComponentModel.Browsable(false)]
        public Guid? SelectedAgencyId;
        public AddAgency()
        {
            InitializeComponent();
            _context = new TravelContext();
        }

        private void LoadCitiesToComboBox()
        {
            var cities = _context.Cities.Select(p => new
            {
                p.Id,
                p.Name
            }).ToList();

            cmbCity.DataSource = null; 
            cmbCity.DisplayMember = "Name";
            cmbCity.ValueMember = "Id";
            cmbCity.DataSource = cities;
        }

        private void LoadSalesPersonsToGrid()
        {
            dgvSalePerson.AutoGenerateColumns = false;

            dgvSalePerson.DataSource = _context.Persons
                .AsNoTracking()
                .Select(p => new
                {
                    p.Id,
                   p.FullName,
                    p.NationalNo
                })
                .ToList();

        }
        private void LoadManagersToComboBox()
        {
            var persons = _context.Persons
                .Select(p => new
                {
                    p.Id,
                    FullName = p.FirstName + " " + p.LastName
                })
                .ToList();

            cmbManager.DataSource = null;
            cmbManager.DisplayMember = "FullName";
            cmbManager.ValueMember = "Id";
            cmbManager.DataSource = persons;

        }

        private void AddAgency_Load(object sender, EventArgs e)
        {
            LoadManagersToComboBox();
            LoadCitiesToComboBox();

            if (SelectedAgencyId.HasValue)
            {
                var agency = _context.Agencies.Find(SelectedAgencyId.Value);

                if (agency != null)
                {
                    txtName.Text = agency.Name;
                    txtTel.Text = agency.Tel;
                    txtAdrres.Text = agency.Address;

                    cmbCity.SelectedValue = agency.CityId;
                    cmbManager.SelectedValue = agency.ManagerId;
                }
            }
            LoadSalesPersonsToGrid();
        }
        private void txtSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "لطفاً نام آژانس را وارد کنید.",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTel.Text))
            {
                MessageBox.Show(
                    "لطفاً شماره تلفن را وارد کنید.",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTel.Focus();
                return;
            }

            if (cmbCity.SelectedValue == null || cmbManager.SelectedValue == null)
            {
                MessageBox.Show(
                    "لطفاً شهر و مدیر آژانس را انتخاب کنید.",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (SelectedAgencyId == null)
            {
                Agency agency = new Agency
                {
                    Id = Guid.NewGuid(),
                    Name = txtName.Text.Trim(),
                    Tel = txtTel.Text.Trim(),
                    Address = txtAdrres.Text.Trim(),
                    CityId = (Guid)cmbCity.SelectedValue,
                    ManagerId = (Guid)cmbManager.SelectedValue
                };

                _context.Agencies.Add(agency);
            }
            else
            {
                var agency = _context.Agencies.Find(SelectedAgencyId.Value);

                if (agency != null)
                {
                    agency.Name = txtName.Text.Trim();
                    agency.Tel = txtTel.Text.Trim();
                    agency.Address = txtAdrres.Text.Trim();
                    agency.CityId = (Guid)cmbCity.SelectedValue;
                    agency.ManagerId = (Guid)cmbManager.SelectedValue;
                }
            }

            _context.SaveChanges();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void cmbManager_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSalesPersonsToGrid();
        }

      
        private void btnSalePerson_Click(object sender, EventArgs e)
        {
            using (var frm = new PersonFormAddEdite())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadManagersToComboBox();
                    LoadSalesPersonsToGrid();
                }
            }
        }
    }
}
