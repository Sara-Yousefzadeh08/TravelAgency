using TravelAgency.Data;
using TravelAgency.Model;

namespace TravelAgency.Forms
{
    public partial class AddAgency : Form
    {
        private readonly TravelContext _context;
        [System.ComponentModel.Browsable(false)]
        public Guid SelectedAgencyId = Guid.Empty;
        public AddAgency()
        {
            InitializeComponent();
            _context = new TravelContext();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void LoadCitiesToComboBox()
        {
            cmbCity.DataSource = _context.Cities.ToList();
            cmbCity.DisplayMember = "Name";
            cmbCity.ValueMember = "Id";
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
        private void AddAgency_Load(object sender, EventArgs e)
        {
            LoadManagersToComboBox();
            LoadCitiesToComboBox();
            if (SelectedAgencyId != Guid.Empty)
            {
                var agency = _context.Agencies.Find(SelectedAgencyId);

                if (agency != null)
                {
                    txtName.Text = agency.Name;
                    txtTel.Text = agency.Tel;
                    txtAdrres.Text = agency.Address;

                    cmbCity.SelectedValue = agency.CityId;
                    cmbManager.SelectedValue = agency.ManagerId;
                }
            }
        }

        private void txtSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("لطفاً نام آژانس را وارد کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTel.Text))
            {
                MessageBox.Show("لطفاً شماره تلفن را وارد کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTel.Focus();
                return;
            }

            if (cmbCity.SelectedValue == null || cmbManager.SelectedValue == null)
            {
                MessageBox.Show("لطفاً شهر و مدیر آژانس را انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (SelectedAgencyId == Guid.Empty)
            {
                Agency agency = new Agency();
                agency.Id = Guid.NewGuid();
                agency.Name = txtName.Text.Trim();
                agency.Tel = txtTel.Text.Trim();
                agency.Address = txtAdrres.Text.Trim();
                agency.CityId = (Guid)cmbCity.SelectedValue;
                agency.ManagerId = (Guid)cmbManager.SelectedValue;

                _context.Agencies.Add(agency);
            }
            else
            {
                var agency = _context.Agencies.Find(SelectedAgencyId);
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

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbCity_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
