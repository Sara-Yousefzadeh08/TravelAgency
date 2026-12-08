using Microsoft.EntityFrameworkCore;
using TravelAgency.Data;
using TravelAgency.Forms;
using TravelAgency.Model;

namespace TravelAgency
{
    public partial class CityForm : BaseForm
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
            if (dgvCities.CurrentRow != null)
            {
                txtName.Text = dgvCities.CurrentRow.Cells[0].Value.ToString();
                txtCode.Text = dgvCities.CurrentRow.Cells[1].Value.ToString();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var name = txtName.Text.Trim();
            var code = txtCode.Text.Trim();
            if (string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show("کد شهر را وارد کنید.");
                return;
            }

            bool nameIsValid =
                !string.IsNullOrWhiteSpace(name) &&
                name.All(c => char.IsLetter(c) || c == ' ');

            bool codeIsValid =
                code.Length == 3 &&
                code.All(char.IsDigit);


            if (!nameIsValid && !codeIsValid)
            {
                MessageBox.Show(
                    "نام شهر فقط باید شامل حروف و فاصله باشد.\n" +
                    "کد شهر باید دقیقاً ۳ رقم باشد.");
                return;
            }


            if (!nameIsValid)
            {
                MessageBox.Show("نام شهر فقط باید شامل حروف و فاصله باشد.");
                return;
            }


            if (!codeIsValid)
            {
                MessageBox.Show("کد شهر باید دقیقاً ۳ رقم باشد.");
                return;
            }


            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("لطفا نام شهر را وارد کنید", "خطا", MessageBoxButtons.OK);
                return;
            }
            if (txtCode.Text.Length != 3 ||
                !txtCode.Text.All(char.IsDigit))
            {
                MessageBox.Show("کد شهر باید دقیقاً ۳ رقم باشد.");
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

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCities.CurrentRow == null)
            {
                MessageBox.Show("لطفا یک سطر را انتخاب کنید", "خطا", MessageBoxButtons.OK);
                return;
            }

            var selectedCity = (City)dgvCities.CurrentRow.DataBoundItem;
            var city = _context.Cities.Find(selectedCity.Id);

            if (city == null)
            {
                MessageBox.Show("شهر پیدا نشد");
                return;
            }

            city.Name = txtName.Text;
            city.AbbrCode = txtCode.Text;
            _context.SaveChanges();
            loadcity();
            txtName.Clear();
            txtCode.Clear();
            MessageBox.Show("ویرایش انجام شد");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCities.CurrentRow == null)
            {
                MessageBox.Show("لطفا یک سطر را انتخاب کنید", "خطا", MessageBoxButtons.OK);
                return;
            }

            var selectedCity = (City)dgvCities.CurrentRow.DataBoundItem;
            var city = _context.Cities.Find(selectedCity.Id);

            if (city == null)
            {
                MessageBox.Show("شهر پیدا نشد");
                return;
            }
            else
            {
                DialogResult result =
                    MessageBox.Show("ایا از حذف خود اطمینان دارید؟", "question", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    _context.Cities.Remove(city);
                    _context.SaveChanges();
                    loadcity();
                    txtName.Clear();
                    txtCode.Clear();
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCode_Click(object sender, EventArgs e)
        {

        }

        private void txtCode_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

