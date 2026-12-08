using Microsoft.EntityFrameworkCore;
using TravelAgency.Data;
using TravelAgency.Model;

namespace TravelAgency.Forms
{
    public partial class AirlineForm : BaseForm
    {
        private readonly TravelContext _context;
        private List<dynamic> _allAirline = new();

        public AirlineForm()
        {
            InitializeComponent();
            _context = new TravelContext();
        }

        public void AirlineForm_Load(object sender, EventArgs e)
        {
            LoadAirlines();
        }
        private void LoadAirlines()
        {
            _allAirline = _context.AirLines
               .Include(airLine => airLine.Manager)
               .Select(airLine => (dynamic)new
               {
                   airLine.Id,
                   airLine.Name,
                   airLine.IataCode,
                   airLine.Tel,
                   airLine.Manager.FullName,
                   airLine.IsDomDesc,
                   airLine.SalePersons
               })
               .ToList();
            dgvAirLine.DataSource = _allAirline;
        }

        private void toolStripButtonNew_Click(object sender, EventArgs e)
        {
            var addAirLine = new AddAirLine();
            addAirLine.ShowDialog();
            LoadAirlines();
        }

        private void toolStripButtonEdit_Click(object sender, EventArgs e)
        {
            if (dgvAirLine.CurrentRow == null)
            {
                MessageBox.Show(@"لطفاً یک ایرلاین را انتخاب کنید.", @"خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var airlineId = (Guid?)dgvAirLine.CurrentRow.Cells["Id"].Value;
            if ( airlineId == null)
            {
                MessageBox.Show("Test");
                return;
            }

            var editForm = new AddAirLine { SelectedAirlineId = airlineId };

            if (editForm.ShowDialog() == DialogResult.OK)
                LoadAirlines();
        }

        private void toolStripButtonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAirLine.CurrentRow == null)
                {
                    MessageBox.Show("اول یک ایرلاین از جدول انتخاب کن.");
                    return;
                }

                var airlineId = (Guid?)dgvAirLine.CurrentRow.Cells["Id"].Value;
                if (airlineId == Guid.Empty || airlineId == null)
                {
                    MessageBox.Show("Test");
                    return;
                }

                var result = MessageBox.Show(
                    @"از حذف این ایرلاین مطمئنی؟",
                    @"تأیید حذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result != DialogResult.Yes)
                    return;

                var airline = _context.AirLines.FirstOrDefault(airLine => airLine.Id == airlineId);
                if (airline == null)
                {
                    MessageBox.Show(@"ایرلاین پیدا نشد");
                    return;
                }

                _context.AirLines.Remove(airline);
                _context.SaveChanges();

                LoadAirlines();

                MessageBox.Show(@"ایرلاین حذف شد");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var search = txtSearch.Text.Trim();
            dgvAirLine.DataSource = _allAirline
                .Where(a => a.Name.Contains(search) || a.IataCode.Contains(search))
                .ToList();
        }

        private void txtSearch_Click(object sender, EventArgs e)
        {

        }
    }
}