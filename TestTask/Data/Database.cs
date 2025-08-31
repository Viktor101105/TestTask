using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestTask.Data
{
    public class DatabaseContext
    {
        public string ConnectionString { get; }

        public DatabaseContext(string connectionString)
        {
            ConnectionString = connectionString;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public void LoadCombo(ComboBox combo, string procedureName, string display, string value)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    combo.DataSource = dt;
                    combo.DisplayMember = display;
                    combo.ValueMember = value;
                    combo.SelectedIndex = -1; 
                }
            }
        }
        public static bool IsConnectionOpened(string connection)
        {
            SqlConnection sqlConnection = null;
            bool find =false;
            try
            {
                sqlConnection = new SqlConnection(connection);
                sqlConnection.Open();
            }
            catch (Exception)
            {
                MessageBox.Show(
                "Произошла ошибка подключения, возможен неверный ввод", "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
                );
            }
            if (sqlConnection.State == ConnectionState.Open)
            {
                MessageBox.Show(
               "Подключение установлено,", "Готово",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information
               );
                find = true;
                Thread.Sleep(1000);
            }
            else
            {
                MessageBox.Show(
                "Произошла ошибка подключения,", "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
                );
            }
            sqlConnection.Close();
            return find;
        }
    }
}