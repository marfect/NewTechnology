using System;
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
    public partial class TablesForm : Form
    {
        string CurrentTable = "";
        string ConnectionString = @"Data Source=0-206-21\SQLEXPRESS;Initial Catalog=Khlyustov_21_2026;Integrated Security=True;TrustServerCertificate=True";
        public TablesForm()
        {
            InitializeComponent();
        }

        private void TableCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            IconLbl.Text = TableCmb.SelectedItem.ToString();
            string Selected = TableCmb.SelectedItem.ToString();
            string SqlTable = "";
            switch (Selected)
            {
                case "Партнеры":
                    SqlTable = "select ID_партнера as [Номер партнера], Тип_партнера as [Тип организации], Наименование_партнера as [Наименование], Директор, Электронная_почта_партнера as [Электронная почта], Телефон_партнера as [Телефон], Юридический_адрес_партнера as [Юридический адрес], ИНН, Рейтинг from Партнер";
                    CurrentTable = "Партнер";
                    break;
                case "Продукция":
                    SqlTable = "select p.ID_продукции as [Номер продукции], p.Наименование_продукции as [Продукция], p.Артикул, p.Минимальная_стоимость_для_партнера as [Стоимость (руб)], t.Тип_продукции as [Тип продукции], m.Тип_материала as [Используемый материал] from Продукция p join Тип_материала m on p.ID_материала = m.ID_материала join Тип_продукции t on p.ID_тип_продукции = t.ID_тип_продукции";
                    CurrentTable = "Продукция";
                    break;
                case "Типы материалов":
                    SqlTable = "select ID_материала as [Номер материала], Тип_материала as [Наименование], Процент_брака_материала as [Процент брака] from Тип_материала";
                    CurrentTable = "Партнер";
                    break;
                case "Типы продукции":
                    SqlTable = "select ID_тип_продукции as [Номер типа продукции], Тип_продукции as [Наименование], Коэффициент_типа_продукции as [Коэффициент] from Тип_продукции";
                    CurrentTable = "Партнер";
                    break;
            }
            LoadData(SqlTable);
        }

        private void LoadData(string SqlTable)
        {
            using (SqlConnection Connection = new SqlConnection(ConnectionString))
            {
                SqlDataAdapter Adapter = new SqlDataAdapter(SqlTable, Connection);
                DataTable DT = new DataTable();
                Adapter.Fill(DT);
                DataTables.DataSource = DT;
                DataTables.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            string Table = TableCmb.SelectedItem.ToString();
            EditAddTables F = new EditAddTables();
            F.ShowDialog();
        }
    }
}
