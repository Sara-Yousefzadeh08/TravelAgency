using Microsoft.EntityFrameworkCore;
using TravelAgency.Data;
using TravelAgency.Model;

namespace TravelAgency.Forms
{
    public partial class AddAgency : BaseForm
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
            var cities = _context.Cities
                .AsNoTracking()
                .Select(c => new
                {
                    c.Id,
                    c.Name
                })
                .ToList();

            cmbCity.DataSource = null;
            cmbCity.DisplayMember = "Name";
            cmbCity.ValueMember = "Id";
            cmbCity.DataSource = cities;
        }

        private void LoadManagersToComboBox()
        {
            var persons = _context.Persons
                .AsNoTracking()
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

        private void LoadSalesPersonsToComboBox()
        {
            Guid? managerPersonId = null;

            if (cmbManager.SelectedValue is Guid id)
            {
                managerPersonId = id;
            }
            else if (Guid.TryParse(cmbManager.SelectedValue?.ToString(), out Guid parsedId))
            {
                managerPersonId = parsedId;
            }

         
            var saleperson = _context.Persons
                .Where(p => !managerPersonId.HasValue || p.Id != managerPersonId.Value)
                .Select(p => new
                {
                    p.Id,
                    FullName = (p.FirstName + " " + p.LastName).Trim()
                })
                .ToList();

            cmbSalePerson.DataSource = null;
            cmbSalePerson.DisplayMember = "FullName";
            cmbSalePerson.ValueMember = "Id"; 
            cmbSalePerson.DataSource = saleperson;
        }

        private void AddAgency_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtName;
            LoadCitiesToComboBox();
            LoadManagersToComboBox();
            LoadSalesPersonsToComboBox();

            if (SelectedAgencyId.HasValue)
            {
                var agency = _context.Agencies
                    .AsNoTracking()
                    .FirstOrDefault(a => a.Id == SelectedAgencyId.Value);

                if (agency != null)
                {
                    txtName.Text = agency.Name;
                    txtTel.Text = agency.Tel;
                    txtAdrres.Text = agency.Address;

                    cmbCity.SelectedValue = agency.CityId;
                    cmbManager.SelectedValue = agency.ManagerId;

                   
                    LoadSalesPersonsToComboBox();

                    if (agency.AirLineAccountManagerId != null)
                    {
                        cmbSalePerson.SelectedValue = agency.AirLineAccountManagerId;
                    }
                    else
                    {
                        cmbSalePerson.SelectedIndex = -1;
                    }
                }
            }
            else
            {
                LoadSalesPersonsToComboBox();
            }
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

            if (!(cmbCity.SelectedValue is Guid cityId))
            {
                MessageBox.Show(
                    "لطفاً شهر آژانس را انتخاب کنید.",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbCity.Focus();
                return;
            }

            if (!(cmbManager.SelectedValue is Guid managerId))
            {
                MessageBox.Show(
                    "لطفاً مدیر آژانس را انتخاب کنید.",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbManager.Focus();
                return;
            }

            if (!(cmbSalePerson.SelectedValue is Guid salePersonId))
            {
                MessageBox.Show(
                    "لطفاً کارشناس فروش را انتخاب کنید.",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbSalePerson.Focus();
                return;
            }


            var salePersonRecord = _context.SalePersons.FirstOrDefault(s => s.PersonId == salePersonId);

            if (salePersonRecord == null)
            {
                salePersonRecord = new SalesMan()
                {
                    Id = Guid.NewGuid(),
                    PersonId = salePersonId
                };
                _context.SalePersons.Add(salePersonRecord);
            }

         
            Guid finalSalePersonId = salePersonRecord.Id;

         

            if (!SelectedAgencyId.HasValue)
            {
             
                var agency = new Agency
                {
                    Id = Guid.NewGuid(),
                    Name = txtName.Text.Trim(),
                    Tel = txtTel.Text.Trim(),
                    Address = txtAdrres.Text.Trim(),
                    CityId = cityId,
                    ManagerId = managerId,
                    AirLineAccountManagerId = finalSalePersonId
                };
                agency.AirLineAccountManagerId = finalSalePersonId;
                _context.Agencies.Add(agency);
            }
            else
            {
                var agency = _context.Agencies
                    .FirstOrDefault(a => a.Id == SelectedAgencyId.Value);

                if (agency == null)
                {
                    MessageBox.Show(
                        "آژانس موردنظر پیدا نشد.",
                        "خطا",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                agency.Name = txtName.Text.Trim();
                agency.Tel = txtTel.Text.Trim();
                agency.Address = txtAdrres.Text.Trim();
                agency.CityId = cityId;
                agency.ManagerId = managerId;
                agency.AirLineAccountManagerId = finalSalePersonId;

                
            }

            //MessageBox.Show(
            //    $"PersonId انتخاب‌شده: {salePersonId}\n" +
            //    $"SalePerson.Id: {salePersonRecord?.Id}\n" +
            //    $"مقدار ذخیره‌شونده در آژانس: {finalSalePersonId}");

            _context.SaveChanges();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void cmbManager_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSalesPersonsToComboBox();
        }

        private void btnSalePerson_Click(object sender, EventArgs e)
        {
            using (var frm = new PersonFormAddEdite())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadManagersToComboBox();
                    LoadSalesPersonsToComboBox();
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}

