using Microsoft.EntityFrameworkCore;
using TravelAgency.Data;
using TravelAgency.Model;

namespace TravelAgency
{
    public partial class CityForm : Form
    {
        private readonly TravelContext _context;
        public CityForm(TravelContext context)
        {
            InitializeComponent();
            _context = new TravelContext();
        }

        //public CityForm(TravelContext context)
        //{
        //    _context=context;
        //}

        private void btnAdd_Click(object sender, EventArgs e)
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

        private void CityForm_Load(object sender, EventArgs e)
        {

            dgvCities.DataSource = _context.Cities.ToList();
            dgvCities.Columns["Id"].Visible = false;
            //dgvCities.Columns["Name"].HeaderText = "نام شهر";
            //dgvCities.Columns["AbbrCode"].HeaderText = "کد اختصاری";
        }

        private void btnUpdate_Click(object sender, EventArgs e)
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

        private void dgvCities_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            txtName.Text = dgvCities.Rows[e.RowIndex].Cells["Name"].Value.ToString();
            txtCode.Text = dgvCities.Rows[e.RowIndex].Cells["AbbrCode"].Value.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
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

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string Search = txtSearch.Text.Trim();
            dgvCities.DataSource = _context.Cities.Include(a => a.Agencies)
                .Where(a => a.Name.Contains(Search) || a.AbbrCode.Contains(Search)).Select(a => new
                {
                    نام_شهر = a.Name,
                    کد_شهر = a.AbbrCode
                }).ToList();
            dgvCities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
