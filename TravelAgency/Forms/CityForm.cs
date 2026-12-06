using Microsoft.EntityFrameworkCore;
using TravelAgency.Data;
using TravelAgency.Model;

namespace TravelAgency
{
    public partial class CityForm : Form
    {
        private List<City> _allCity = new();
        private readonly TravelContext _context;
        public CityForm(TravelContext context)
        {
            InitializeComponent();
            _context = new TravelContext();
        }
        public void loadcity()
        {
            dgvCities.AutoGenerateColumns = false;
            _allCity = _context.Cities.ToList();
            dgvCities.DataSource = null;
            dgvCities.DataSource = _allCity;
        }
        private void CityForm_Load(object sender, EventArgs e)
        {
            loadcity();
        }
        private void dgvCities_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex < 0)
            //    return;

            //txtName.Text = dgvCities.Rows[e.RowIndex].Cells["Name"].Value.ToString();
            //txtCode.Text = dgvCities.Rows[e.RowIndex].Cells["AbbrCode"].Value.ToString();
        }
        private void toolStripButton1_Click(object sender, EventArgs e)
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

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (dgvCities.CurrentRow == null)
            {
                MessageBox.Show("لطفا یک سطر را انتخاب کنید", "خطا", MessageBoxButtons.OK);
                return;
            }

            var id = (Guid)dgvCities.CurrentRow.Cells[0].Value;
            var city = _context.Cities.Find(id);
            if (city == null)
            {
                MessageBox.Show("شهر پیدا نشد");
                return;
            }
            city.Name = txtName.Text;
            city.AbbrCode = txtCode.Text;
            _context.SaveChanges();
            dgvCities.DataSource = _context.Cities.ToList();
            txtName.Clear();
            txtCode.Clear();
            MessageBox.Show("ویرایش انجام شد");
        }
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (dgvCities.CurrentRow == null)
            {
                MessageBox.Show("لطفا یک سطر را انتخاب کنید", "خطا", MessageBoxButtons.OK);
                return;
            }

            var id = (Guid)dgvCities.CurrentRow.Cells[0].Value;
            var city = _context.Cities.Find(id);

            if (city == null)
            {

                MessageBox.Show("شهر پیدا نشد");
                return;
            }
            else
            {
                DialogResult result = MessageBox.Show("ایا از حذف خود اطمینان دارید؟", "question", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    _context.Cities.Remove(city);
                    _context.SaveChanges();
                    dgvCities.DataSource = _context.Cities.ToList();
                    txtName.Clear();
                    txtCode.Clear();
                }
            }
        }
        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {
            string Search = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(Search))
            {
                dgvCities.DataSource = _allCity;
            }
            else
            {
                dgvCities.DataSource = _allCity.Where(a => a.Name.Contains(Search)
                                              || a.AbbrCode.Contains(Search)).ToList();
            }
        }
    }
}
