using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TravelAgency.Data;
using TravelAgency.Model;
using System.Linq;

namespace TravelAgency.Forms
{
    public partial class AddAirLine : Form
    {
        private readonly TravelContext _context;
        public AddAirLine()
        {
            InitializeComponent();
            _context = new TravelContext();
            LoadManagers();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim().Length != 2)
            {
                DialogResult Result = MessageBox.Show("کد ایرلاین باید دقیقا 2 رقمی باشد", "خطا", MessageBoxButtons.OK);
                return;
            }

            var newAir = new AirLine()
            {
                Name = txtName.Text,
                IsDom = radioButton1.Checked,
                IataCode = txtCode.Text,
                Tel = txtTel.Text,
                ManagerId = (Guid?)cmbManager.SelectedValue
            };

            var selectedSalePerson = cmbSalePerson.SelectedItem as SalesMan;
            if (selectedSalePerson != null)
            {
                newAir.SalePersons.Add(selectedSalePerson);
            }

            _context.AirLines.Add(newAir);
            _context.SaveChanges();

            this.Close();

            _context.AirLines.Add(newAir);
            _context.SaveChanges();

            this.Close();
        }

        private void AddAirLine_Click(object sender, EventArgs e)
        {
            using (var form = new PersonForm())
            {
                form.ShowDialog();
            }

            LoadManagers();
        }
        private void LoadManagers()
        {
            var people = _context.Persons
                .OrderBy(p => p.FirstName)
                .ToList();

            cmbManager.DataSource = null;
            cmbManager.DataSource = people;
            cmbManager.DisplayMember = nameof(Person.FirstName);
            cmbManager.ValueMember = nameof(Person.Id);
        }

    }
}
