using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TravelAgency.Data;
using TravelAgency.Model;

namespace TravelAgency.Forms
{
    public partial class PersonFormAddEdite : Form
    {
        Person person;
        [System.ComponentModel.DesignerSerializationVisibility(
    System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Guid? PersonId { get; set; }

        private readonly TravelContext _context;
        public PersonFormAddEdite()
        {
            InitializeComponent();
            _context = new TravelContext();
        }

        private void PersonFormAddEdite_Load(object sender, EventArgs e)
        {
            if (PersonId == null)
                return;

            var person = _context.Persons.Find(PersonId.Value);

            if (person == null)
            {
                MessageBox.Show("شخص پیدا نشد.");
                Close();
                return;
            }
            txtName.Text = person.FirstName;
            txtFamilly.Text = person.LastName;
            txtNationalCode.Text = person.NationalNo;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text.Trim()))
            {
                MessageBox.Show("لطفا نام را وارد کنید");
                return;
            }

            Person person;

            if (PersonId == null)
            {
                person = new Person();
                _context.Persons.Add(person);
            }
            else
            {
                person = _context.Persons.Find(PersonId.Value);

                if (person == null)
                {
                    MessageBox.Show("شخص پیدا نشد.");
                    return;
                }
            }
            person.FirstName = txtName.Text.Trim();
            person.LastName = txtFamilly.Text.Trim();
            person.NationalNo = txtNationalCode.Text.Trim();

            _context.SaveChanges();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
