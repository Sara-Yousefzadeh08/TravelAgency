using TravelAgency.Data;
using TravelAgency.Model;

namespace TravelAgency.Forms
{
    public partial class PersonFormAddEdite : Form
    {
        Person person;
        private Guid? PersonId { get; set; }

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

            try
            {
                if (PersonId == null)
                {
                    var newPerson = new Person
                    {
                        Id = Guid.NewGuid(),
                        FirstName = txtName.Text.Trim(),
                        LastName = txtFamilly.Text.Trim(),
                        NationalNo = txtNationalCode.Text.Trim()
                    };

                    _context.Persons.Add(newPerson);
                }
                else
                {
                    var personToEdit = _context.Persons.Find(PersonId.Value);

                    if (personToEdit == null)
                    {
                        MessageBox.Show("شخص پیدا نشد.");
                        return;
                    }

                    personToEdit.FirstName = txtName.Text.Trim();
                    personToEdit.LastName = txtFamilly.Text.Trim();
                    personToEdit.NationalNo = txtNationalCode.Text.Trim();
                }

                int count = _context.SaveChanges();

                MessageBox.Show($"ذخیره انجام شد. تعداد تغییرات: {count}");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message,
                    "خطا هنگام ذخیره"
                );
            }
        }
    }
}
