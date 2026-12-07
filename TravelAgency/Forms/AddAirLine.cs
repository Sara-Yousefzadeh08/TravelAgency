using System.ComponentModel;
using TravelAgency.Data;
using TravelAgency.Model;

namespace TravelAgency.Forms
{
    public partial class AddAirLine : Form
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

            if (SelectedAirlineId != null)
            {
                var airline = _context.AirLines.Find(SelectedAirlineId);
                if (airline != null)
                {
                    txtName.Text = airline.Name;
                    txtCode.Text = airline.IataCode;
                    txtTel.Text = airline.Tel;

                    if (airline.ManagerId.HasValue)
                    {
                        cmbManager.SelectedValue = airline.ManagerId.Value;
                    }
                    else
                    {
                        cmbManager.SelectedIndex = -1;
                    }
                }
            }
        }
        private void cmbManager_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSalesPersonsToGrid();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Guid? selectedManagerId = null;
            if (cmbManager.SelectedValue != null && Guid.TryParse(cmbManager.SelectedValue.ToString(), out Guid mId))
            {
                selectedManagerId = mId;
            }

         
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("لطفاً نام ایرلاین را وارد کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

         
            if (SelectedAirlineId == null) 
            {
                AirLine newAirline = new AirLine
                {
                    Id = Guid.NewGuid(),
                    Name = txtName.Text.Trim(),
                    IataCode = txtCode.Text.Trim(),
                    Tel = txtTel.Text.Trim(),
                    ManagerId = selectedManagerId,
                    IsDom = rdiodom.Checked 
                };

                _context.AirLines.Add(newAirline);
            }
            else
            {
                var existingAirline = _context.AirLines.Find(SelectedAirlineId.Value);

                if (existingAirline != null)
                {
                    existingAirline.Name = txtName.Text.Trim();
                    existingAirline.IataCode = txtCode.Text.Trim();
                    existingAirline.Tel = txtTel.Text.Trim();
                    existingAirline.ManagerId = selectedManagerId;
                    existingAirline.IsDom = rdiodom.Checked;
                }
            }

        
            _context.SaveChanges();

            MessageBox.Show("اطلاعات با موفقیت ذخیره شد.", "ثبت موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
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

