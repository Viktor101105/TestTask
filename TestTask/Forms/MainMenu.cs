using System;
using System.Windows.Forms;
using TestTask.Data;

namespace TestTask
{
    public partial class MainMenu : Form
    {
        private readonly DatabaseContext _db;
        public MainMenu(DatabaseContext dbContext)
        {
            InitializeComponent();
            _db = dbContext;
        }

        private void Select_Button_Click(object sender, EventArgs e)
        {
            this.Hide();
            SelectForm selectForm = new SelectForm(_db);
            selectForm.Show();
        }

        private void Statistics_Button_Click(object sender, EventArgs e)
        {
            this.Hide();
            StatisticForm stat = new StatisticForm(_db);
            stat.Show();
        }

        private void MainMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}