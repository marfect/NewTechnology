using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Новые_технологии
{
    public partial class MainForm : Form
    {
        string ConnectionString = @"Data Source=0-206-21\SQLEXPRESS;Initial Catalog=Khlyustov_21_2026;Integrated Security=True;TrustServerCertificate=True";
        string Query = @"SELECT z.ID_заявки [Номер заявки], p.Наименование_партнера AS [Партнер], pr.Наименование_продукции AS [Продукция], z.Количество_продукции AS [Количество], (z.Количество_продукции * pr.Минимальная_стоимость_для_партнера) as [Стоимость (руб)]
        From Заявка z
        Join Партнер p ON z.ID_партнера = p.ID_партнера  
        Join Продукция pr ON z.ID_продукции = pr.ID_продукции";
        public void LoadData()
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(ConnectionString))
                {
                    Connection.Open();
                    SqlDataAdapter Adapter = new SqlDataAdapter(Query, Connection);
                    DataTable Table = new DataTable();
                    Adapter.Fill(Table);
                    ZayavkiTable.DataSource = null;
                    ZayavkiTable.DataSource = Table;
                    ZayavkiTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    if (ZayavkiTable.Columns["ID_заявки"] != null)
                    {
                        ZayavkiTable.Columns["ID_заявки"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }
        public MainForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            AddDataForm AddDataForm = new AddDataForm();
            if (AddDataForm.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void DelBtn_Click(object sender, EventArgs e)
        {
            if (ZayavkiTable.SelectedRows.Count > 0)
            {
                var Result = MessageBox.Show("Удалить выбранную заявку?", "Подтверждение", MessageBoxButtons.YesNo);
                if (Result == DialogResult.Yes)
                {
                    int Id = Convert.ToInt32(ZayavkiTable.SelectedRows[0].Cells["Номер заявки"].Value);
                    using (SqlConnection Connection = new SqlConnection(ConnectionString))
                    {
                        Connection.Open();
                        string DeleteQuery = "delete from Заявка where ID_заявки = @Id";
                        using (SqlCommand Cmd = new SqlCommand(DeleteQuery, Connection))
                        {
                            Cmd.Parameters.AddWithValue("@Id", Id);
                            Cmd.ExecuteNonQuery();
                        }
                    }
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Выберите строку для удаления");
                }
            }
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void TableBtn_Click(object sender, EventArgs e)
        {
            TablesForm TablesForm = new TablesForm();
            TablesForm.ShowDialog();
        }

        private void RenameBtn_Click(object sender, EventArgs e)
        {
            if (ZayavkiTable.CurrentRow != null)
            {
                int Id = Convert.ToInt32(ZayavkiTable.CurrentRow.Cells["Номер заявки"].Value);
                string Partner = ZayavkiTable.CurrentRow.Cells["Партнер"].Value.ToString();
                string Product = ZayavkiTable.CurrentRow.Cells["Продукция"].Value.ToString();
                int Count = Convert.ToInt32(ZayavkiTable.CurrentRow.Cells["Количество"].Value);
                EditZayavkaForm F = new EditZayavkaForm(Id, Partner, Product, Count);
                if (F.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                    MessageBox.Show($"Заявка номер {Id} успешно изменена. Изменения сохранены");
                }
            }
            else
            {
                MessageBox.Show("Выберите строку заявки для редактирования");
            }
        }
    }
}