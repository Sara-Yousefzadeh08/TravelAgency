using Microsoft.EntityFrameworkCore;
using TravelAgency.Data;
using TravelAgency.Forms;

namespace TravelAgency
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnCity_Click(object sender, EventArgs e)
        {
           
            var context = new TravelContext();
            var cityForm = new CityForm(context);
            cityForm.ShowDialog();
        }

        private void btnAgency_Click(object sender, EventArgs e)
        {
            var agencyForm = new AgencyForm();
            agencyForm.ShowDialog();
        }

        private void btnAirLine_Click(object sender, EventArgs e)
        {
            var airlineForm = new AirlineForm();
            airlineForm.ShowDialog();
        }
    }
}
