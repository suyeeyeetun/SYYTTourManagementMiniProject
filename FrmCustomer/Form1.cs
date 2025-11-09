using SYYTTourManagementMiniProject.Database.AppDbContextModels;

namespace FrmCustomer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void regBtn_Click(object sender, EventArgs e)
        {
            AppDbContext db = new AppDbContext();
            db.TblCustomers.Add(new TblCustomer
            {
                FullName = fullName.Text,
                Email = Email.Text
            });
            db.SaveChanges();
        }
    }
}
