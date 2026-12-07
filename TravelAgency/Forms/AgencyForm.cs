using Microsoft.EntityFrameworkCore;
using TravelAgency.Data;
using TravelAgency.Model;

namespace TravelAgency.Forms
{
    public partial class AgencyForm : Form
    {
        public Guid? SelectedAgencyId;
        private List<dynamic> _agencyload = new();
        private readonly TravelContext _context;
        public AgencyForm()
        {
            InitializeComponent();
            _context = new TravelContext();
        }

        private void loadAgency()
        {
            dgvAgency.AutoGenerateColumns = false;

            _agencyload = _context.Agencies
                .Select(agency => new
                {
                   // agency.Id,
                    agency.Name,
                    agency.Address,
                    agency.Tel,
                    City = agency.City == null ? "" : agency.City.Name,
                    Manager = agency.Manager == null ? "" : agency.Manager.FullName
                })
                .ToList()
                .Cast<dynamic>()
                .ToList();

            dgvAgency.DataSource = null;
            dgvAgency.DataSource = _agencyload;
        }
        private void AgencyForm_Load(object sender, EventArgs e)
        {
            loadAgency();
        }

        private void btn_Click(object sender, EventArgs e)
        {
            using (var addagency = new AddAgency())
            {
                if (addagency.ShowDialog() == DialogResult.OK)
                {
                    loadAgency(); 
                }
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (dgvAgency.CurrentRow == null)
            {
                MessageBox.Show(@"لطفاً یک آژانس را انتخاب کنید.", @"خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var agencyid = (Guid?)dgvAgency.CurrentRow.Cells["Id"].Value;
            if ( agencyid == null)
            {
                MessageBox.Show("Test");
                return;
            }

            var editForm = new AddAgency() { SelectedAgencyId = agencyid };

            if (editForm.ShowDialog() == DialogResult.OK)
                loadAgency();
        }
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAgency.CurrentRow == null)
                {
                    MessageBox.Show(@"اول یک آژانس از جدول انتخاب کن.");
                    return;
                }

                var agencyid = (Guid?)dgvAgency.CurrentRow.Cells["Id"].Value;
                if ( agencyid == null)
                {
                    MessageBox.Show(@"Test");
                    return;
                }

                var result = MessageBox.Show(
                    @"از حذف این آژانس مطمئنی؟",
                    @"تأیید حذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result != DialogResult.Yes)
                    return;

                var agencies = _context.Agencies.FirstOrDefault(agency=> agency.Id == agencyid);
                if (agencies == null)
                {
                    MessageBox.Show(@"آژانس پیدا نشد");
                    return;
                }

                _context.Agencies.Remove(agencies);
                _context.SaveChanges();

                loadAgency();

                MessageBox.Show(@"آژانس حذف شد");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void txtseearch_TextChanged(object sender, EventArgs e)
        {
            var search = txtseearch.Text.Trim();
            dgvAgency.DataSource = _agencyload
                .Where(a => a.Name.Contains(search) || a.Tel.Contains(search))
                .ToList();
        }
    }
}
