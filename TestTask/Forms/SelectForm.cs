using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TestTask.Data;

namespace TestTask
{
    public partial class SelectForm : Form
    {
        private int? currentStatId = null;
        private int? currentDepId = null;
        private int? currentPostId = null;
        private string currentSecondName = null;
        private string currentSortColumns = null;
        private readonly DatabaseContext _db;
        private static string Normalize(string s) => (s ?? "").Replace("\"", "").Trim();

        private readonly Dictionary<string, string> _orderMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["ФИО"] = "(last_name + ' ' + first_name + ' ' + second_name)",
            ["Наименование статуса"] = "s.name",
            ["Наименование отдела"] = "d.name",
            ["Наименование должности"] = "post.name",
            ["Дата приема"] = "date_employ",
            ["Дата увольнения"] = "date_uneploy"
        };
        public SelectForm(DatabaseContext dbContext)
        {
            InitializeComponent();
            _db = dbContext;
        }

        private void LoadQuerry()
        {
            using (SqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("Workers_Show", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                }

            }
        }
        private void LoadQuerry(string sortColumns = null,int? statId = null, int? depId = null, int? postId = null, string secondName = null)
        {
            using (SqlConnection conn = _db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("Workers_Show", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@statId", (object)statId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@depId", (object)depId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@postId", (object)postId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@second_name", (object)secondName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@sortColumns", string.IsNullOrEmpty(sortColumns) ? (object)DBNull.Value : sortColumns);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
        }
       
        private void ConfirmSort_Click(object sender, EventArgs e)
        {
            var selectedSqlPieces = checkedListBox.CheckedItems
                .Cast<object>()
                .Select(x => Normalize(x.ToString()))
                .Where(x => _orderMap.ContainsKey(x))
                .Select(x => _orderMap[x])
                .ToList();

            if (selectedSqlPieces.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одно поле для сортировки.");
                currentSortColumns = null;
                LoadQuerry(currentSortColumns, currentStatId, currentDepId, currentPostId, currentSecondName);
                return;
            }

            currentSortColumns = string.Join(", ", selectedSqlPieces);


            LoadQuerry(currentSortColumns, currentStatId, currentDepId, currentPostId, currentSecondName);

        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainMenu main = new MainMenu(_db);
            main.Show();
        }

        private void ApplyFilterButton_Click(object sender, EventArgs e)
        {
            currentStatId = comboStatus.SelectedValue as int?;
            currentDepId = comboDep.SelectedValue as int?;
            currentPostId = comboPost.SelectedValue as int?;
            currentSecondName = string.IsNullOrWhiteSpace(textBoxLastName.Text)
                                    ? null
                                    : textBoxLastName.Text;

            LoadQuerry(currentSortColumns, currentStatId, currentDepId, currentPostId, currentSecondName);
        }

        private void SelectForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "ФИО")
            {
                var row = dataGridView1.Rows[e.RowIndex];
                var dateUneploy = row.Cells["Дата увольнения"].Value;

                if (checkBox1.Checked && dateUneploy != DBNull.Value && dateUneploy != null)
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.SelectionForeColor = Color.Red;
                }
                else
                {
                    e.CellStyle.ForeColor = Color.Black;
                    e.CellStyle.SelectionForeColor = Color.Black;
                }
            }
        }

        private void SelectForm_Load_1(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedListBox.Items.Count; i++)
            {
                checkedListBox.Items[i] = Normalize(checkedListBox.Items[i].ToString());
            }

            LoadQuerry();
            _db.LoadCombo(comboStatus, "GetStatuses", "Name", "Id");
            _db.LoadCombo(comboDep, "GetDeps", "Name", "Id");
            _db.LoadCombo(comboPost, "GetPosts", "Name", "Id");
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            dataGridView1.Refresh();
        }
    }
}
