using System.DirectoryServices.ActiveDirectory;
using TravelAgency.Data;
using TravelAgency.Forms;

namespace TravelAgency
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCity_Click(object sender, EventArgs e)
        {
            var context = new TravelContext();
            CityForm cityform = new CityForm(context);
            cityform.ShowDialog();
        }

        private void btnAgency_Click(object sender, EventArgs e)
        {
            AgencyForm agencyform = new AgencyForm();
            agencyform.ShowDialog();
        }

        private void btnAirLine_Click(object sender, EventArgs e)
        {
            AirlineForm airlineform = new AirlineForm();
            airlineform.ShowDialog();
        }
    }
}
