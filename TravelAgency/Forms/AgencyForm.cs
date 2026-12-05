using TravelAgency.Data;

namespace TravelAgency.Forms
{
    public partial class AgencyForm : Form
    {
        public Guid SelectedAgencyId = Guid.Empty;
        private readonly TravelContext _context;
        public AgencyForm()
        {
            InitializeComponent();
            _context = new TravelContext();
        }

        private void AgencyForm_Load(object sender, EventArgs e)
        {
            dgvAgency.DataSource = _context.Agencies.ToList();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            AddAgency addagency = new AddAgency();


            if (addagency.ShowDialog() == DialogResult.OK)
            {
                dgvAgency.DataSource = _context.Agencies.ToList();
            }
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvAgency.CurrentRow != null)
            {
                Guid agencyId = (Guid)dgvAgency.CurrentRow.Cells["Id"].Value;

                AddAgency editForm = new AddAgency();
                editForm.SelectedAgencyId = agencyId;

                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    dgvAgency.DataSource = null;
                    using (var db = new TravelContext())
                    {
                        dgvAgency.DataSource = db.Agencies.ToList();
                    }
                }
            }
            else
            {
                MessageBox.Show("لطفاً یک آژانس را از جدول انتخاب کنید.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAgency.CurrentRow != null)
            {
                if (MessageBox.Show("آیا از حذف این آژانس اطمینان دارید؟", "تأیید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Guid agencyId = (Guid)dgvAgency.CurrentRow.Cells["Id"].Value;
                    var agency = _context.Agencies.Find(agencyId);

                    if (agency != null)
                    {
                        _context.Agencies.Remove(agency);
                        _context.SaveChanges();

                        dgvAgency.DataSource = _context.Agencies.ToList();
                        MessageBox.Show("آژانس با موفقیت حذف شد.", "عملیات موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("لطفاً سطر مورد نظر را انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            using (var db = new TravelContext())
            {
                if (string.IsNullOrEmpty(searchText))
                {
                    dgvAgency.DataSource = db.Agencies.ToList();
                }
                else
                {
                    dgvAgency.DataSource = db.Agencies
                        .Where(a => a.Name.Contains(searchText) ||
                                    a.Tel.Contains(searchText) ||
                                    a.Address.Contains(searchText))
                        .ToList();
                }
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
         

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
