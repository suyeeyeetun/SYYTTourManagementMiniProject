using SYYTTourManagementMiniProject.Database.AppDbContextModels;

namespace FrmTourPackage
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            AppDbContext db = new AppDbContext();
            db.TblTourPackages.Add(new TblTourPackage
            {
                CreateDateTime = DateTime.Now,
                DeleteFlag = false,
                PackageName = PackageName.Text,
                Destination = Destination.Text,
                DurationDays = Convert.ToInt32(Duration.Text),
                PricePerPerson = Convert.ToDecimal(PricePerPerson.Text),
                StartDate = DateOnly.FromDateTime(Convert.ToDateTime(StartDate.Text)),
                EndDate = DateOnly.FromDateTime(Convert.ToDateTime(EndDate.Text)),
            });
            db.SaveChanges();
        }
    }
}
