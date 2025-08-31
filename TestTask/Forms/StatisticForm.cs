using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using TestTask.Data;

namespace TestTask
{
    public partial class StatisticForm : Form
    {
        private readonly DatabaseContext _db;
        
        public StatisticForm(DatabaseContext dbContext)
        {
            InitializeComponent();
            _db = dbContext;
        }
        private void StatisticForm_Load_1(object sender, EventArgs e)
        {
            _db.LoadCombo(comboBoxStatus, "GetStatuses", "Name", "Id");


            dateTimePickerFrom.Value = DateTime.Today.AddMonths(-1);
            dateTimePickerTo.Value = DateTime.Today;
        }
        private void ConfirmButton_Click(object sender, EventArgs e)
        {
            int? statusId = comboBoxStatus.SelectedValue as int?;
            DateTime dateFrom = dateTimePickerFrom.Value.Date;
            DateTime dateTo = dateTimePickerTo.Value.Date;
            bool isEmploy = comboBoxType.SelectedItem.ToString() == "Принятые";

            if (dateFrom > dateTo)
            {
                MessageBox.Show("Дата начала не может быть больше даты окончания!");
                return;
            }
            using (SqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("GetWorkersStats", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@statusId", (object)statusId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@dateFrom", dateFrom);
                    cmd.Parameters.AddWithValue("@dateTo", dateTo);
                    cmd.Parameters.AddWithValue("@isEmploy", isEmploy ? 1 : 0);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewStats.DataSource = dt;
                    dataGridViewStats.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainMenu menu = new MainMenu(_db);
            menu.Show();
        }

        private void StatisticForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
