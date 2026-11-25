using TravelAgency.Data;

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
    }
}
