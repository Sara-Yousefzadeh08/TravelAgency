using Microsoft.EntityFrameworkCore;
using TravelAgency.Data;
using TravelAgency.Model;

namespace TravelAgency.Forms
{
    public partial class AgencyForm : BaseForm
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
            dgvAgency.DataSource = null;

            _agencyload = _context.Agencies
                .Include(a => a.City)
                .Include(a => a.Manager)
                .Include(a => a.AirLineAccountManager)
                .ThenInclude(s => s.Person)
                .Select(agency => new
                {
                    agency.Id,
                    agency.Name,
                    agency.Address,
                    agency.Tel,
                    City = agency.City == null ? "" : agency.City.Name,
                    Manager = agency.Manager == null ? "" : agency.Manager.FullName,
                    SalesPerson = agency.AirLineAccountManager == null
                                  || agency.AirLineAccountManager.Person == null
                        ? ""
                        : agency.AirLineAccountManager.Person.FullName
                })
                .ToList()
                .Cast<dynamic>()
                .ToList();

            dgvAgency.DataSource = _agencyload;

            if (dgvAgency.Columns["Id"] != null)
                dgvAgency.Columns["Id"].Visible = false;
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

           
            var cellValue = dgvAgency.CurrentRow.Cells["Id"]?.Value;
            if (cellValue == null || !Guid.TryParse(cellValue.ToString(), out Guid agencyid))
            {
                MessageBox.Show(@"شناسه آژانس در جدول یافت نشد یا معتبر نیست.", @"خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var editForm = new AddAgency() { SelectedAgencyId = agencyid };

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                loadAgency();
            }
        }
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAgency.CurrentRow == null)
                {
                    MessageBox.Show(@"اول یک آژانس از جدول انتخاب کن.", @"خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // خواندن امن Guid
                var cellValue = dgvAgency.CurrentRow.Cells["Id"]?.Value;
                if (cellValue == null || !Guid.TryParse(cellValue.ToString(), out Guid agencyid))
                {
                    MessageBox.Show(@"شناسه آژانس در جدول یافت نشد یا معتبر نیست.", @"خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                var agency = _context.Agencies.FirstOrDefault(a => a.Id == agencyid);
                if (agency == null)
                {
                    MessageBox.Show(@"آژانس پیدا نشد.", @"خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _context.Agencies.Remove(agency);
                _context.SaveChanges();

                loadAgency();

                MessageBox.Show(@"آژانس با موفقیت حذف شد.", @"موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(@"خطا در حذف آژانس: " + ex.Message, @"خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
