using System.ComponentModel;
using TravelAgency.Data;
using TravelAgency.Model;
using Microsoft.EntityFrameworkCore;


namespace TravelAgency.Forms
{
    public partial class AddAirLine : BaseForm
    {
        private readonly TravelContext _context;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Guid? SelectedAirlineId { get; set; }

        public AddAirLine()
        {
            InitializeComponent();
            _context = new TravelContext();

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
        private void SelectSalesPersonsForEdit(List<SalesMan> salesPersons)
        {
            if (salesPersons == null || salesPersons.Count == 0)
                return;

            foreach (DataGridViewRow row in dgvSalePerson.Rows)
            {
                if (row.IsNewRow)
                    continue;

                object value = row.Cells["Id"].Value;

                if (value == null)
                    continue;

                if (Guid.TryParse(value.ToString(), out Guid rowId))
                {
                    bool isRelated = salesPersons.Any(person => person.Id == rowId);

                    if (isRelated)
                    {
                        row.Selected = true;
                    }
                }
            }

        }

        private void LoadSalesPersonsToGrid()
        {
            Guid? selectedManagerId = null;
            if (cmbManager.SelectedValue != null && Guid.TryParse(cmbManager.SelectedValue.ToString(), out Guid mId))
            {
                selectedManagerId = mId;
            }

            dgvSalePerson.DataSource = _context.Persons
                .Where(Saleperson => selectedManagerId == null || Saleperson.Id != selectedManagerId.Value)
                .Select(Saleperson => new
                {
                    Saleperson.FullName,
                    Saleperson.NationalNo
                }).ToList();
            dgvSalePerson.Columns["Id"].Visible = false;

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            PersonFormAddEdite manageradd = new PersonFormAddEdite();
            if (manageradd.ShowDialog() == DialogResult.OK)
            {
                LoadManagersToComboBox();
            }
        }
        private void AddAirLine_Load(object sender, EventArgs e)
        {
            LoadManagersToComboBox();
            LoadSalesPersonsToGrid();

            if (SelectedAirlineId == null)
                return;

            var airline = _context.AirLines
                .Include(a => a.SalePersons)
                .FirstOrDefault(a => a.Id == SelectedAirlineId);

            if (airline == null)
            {
                MessageBox.Show("ایرلاین موردنظر پیدا نشد.");
                return;
            }


            txtName.Text = airline.Name;
            txtCode.Text = airline.IataCode;
            txtTel.Text = airline.Tel;

            int count = airline.SalePersons?.Count ?? 0;

         

            SelectSalesPersonsForEdit(airline.SalePersons);

        }
        private void cmbManager_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSalesPersonsToGrid();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            Guid? selectedManagerId = null;

            if (cmbManager.SelectedValue != null &&
                Guid.TryParse(cmbManager.SelectedValue.ToString(), out Guid mId))
            {
                selectedManagerId = mId;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "لطفاً نام ایرلاین را وارد کنید.",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtName.Focus();
                return;
            }

            var selectedIds = new List<Guid>();

            foreach (DataGridViewRow row in dgvSalePerson.SelectedRows)
            {
                if (row.IsNewRow)
                    continue;

                if (Guid.TryParse(row.Cells["Id"].Value?.ToString(), out Guid personId))
                {
                    selectedIds.Add(personId);
                }
            }

            try
            {
                AirLine airline;

                if (SelectedAirlineId == null)
                {
                    airline = new AirLine
                    {
                        Id = Guid.NewGuid()
                    };

                    _context.AirLines.Add(airline);
                }
                else
                {
                    airline = _context.AirLines
                        .Include(a => a.SalePersons)
                        .FirstOrDefault(a => a.Id == SelectedAirlineId.Value);

                    if (airline == null)
                    {
                        MessageBox.Show("ایرلاین موردنظر پیدا نشد.");
                        return;
                    }
                }

                airline.Name = txtName.Text.Trim();
                airline.IataCode = txtCode.Text.Trim();
                airline.Tel = txtTel.Text.Trim();
                airline.ManagerId = selectedManagerId;
                airline.IsDom = rdiodom.Checked;

                
                airline.SalePersons.Clear();

                var selectedSalesPersons = _context.SalePersons
                    .Where(person => selectedIds.Contains(person.Id))
                    .ToList();

                foreach (var person in selectedSalesPersons)
                {
                    airline.SalePersons.Add(person);
                }

                _context.SaveChanges();

                MessageBox.Show(
                    "اطلاعات با موفقیت ذخیره شد.",
                    "ثبت موفق",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "ذخیره‌سازی انجام نشد:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            PersonFormAddEdite frm = new PersonFormAddEdite();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadSalesPersonsToGrid();
            }
        }

        private void dgvSalePerson_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

