using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Windows.Forms;
using TestTask.Data;

namespace TestTask
{
    public partial class ConnectionForm : Form
    {
        public ConnectionForm()
        {
            InitializeComponent();
        }

        private void TextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                string connection = TextBox1.Text;
                if (DatabaseContext.IsConnectionOpened(connection) == true)
                {
                    this.Hide();
                    DatabaseContext dbContext = new DatabaseContext(connection);
                    MainMenu secondform = new MainMenu(dbContext);
                    secondform.Show();
                }

            }
        }

        private void ConnectionForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
