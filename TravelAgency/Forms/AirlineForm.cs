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
    public partial class AirlineForm : Form
    {
        private readonly TravelContext _context;
        public AirlineForm()
        {
            InitializeComponent();
            _context = new TravelContext();

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void AirlineForm_Load(object sender, EventArgs e)
        {
            dgvAirLine.DataSource = _context.AirLines.ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddAirLine add = new AddAirLine();
            add.ShowDialog();
            dgvAirLine.DataSource = _context.AirLines.ToList();
        }
        //public void LoadAirlinesGrid()
        //{
        //    dgvAirLine.DataSource = _context.AirLines.ToList();
        //}

    }
}