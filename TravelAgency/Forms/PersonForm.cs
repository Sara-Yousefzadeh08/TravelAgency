using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TravelAgency.Data;

namespace TravelAgency.Forms
{
    public partial class PersonForm : Form
    {
        private readonly TravelContext _context;
        public PersonForm()
        {
            InitializeComponent();
            _context=new TravelContext();
        }

        private void PersonForm_Load(object sender, EventArgs e)
        {
            dgvPersons.DataSource = _context.Persons.ToList();
        }
    }
}
