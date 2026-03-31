using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Новые_технологии
{
    public partial class EditAddTables : Form
    {
        private bool IsEdit;
        private int CurrentId = -1;
        string TableName;
        string ConnectionString = @"Data Source=0-206-21\SQLEXPRESS;Initial Catalog=Khlyustov_21_2026;Integrated Security=True;TrustServerCertificate=True";
        public EditAddTables()
        {
            InitializeComponent();
            IsEdit = false;
            this.Text = "Добавить тип материала";
        }
        public EditAddTables(int id, string name, string procent)
        {
            InitializeComponent();
            IsEdit = true;
            CurrentId = id;
            NameTxt.Text = name;
            ProcTxt.Text = procent;
            this.Text = "Редактирование типа материала";
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            string Sql = (IsEdit) ? "Update Тип_материала set Тип_материала = @name, Коэффициент_брака_материала = @procent where ID_материала = @id" : "insert into Тип_материала (Наименование_материала, Процент_брака_материала) values (@name, @procent)";
            using (SqlConnection Connection = new SqlConnection(ConnectionString))
            {
                SqlCommand Cmd = new SqlCommand(Sql, Connection);
                Cmd.Parameters.AddWithValue("@name", NameTxt.Text);
                Cmd.Parameters.AddWithValue("@procent", decimal.Parse(ProcTxt.Text.Replace(',', '.')));
                if (IsEdit) Cmd.Parameters.AddWithValue("@id", CurrentId);
                Connection.Open();
                Cmd.ExecuteNonQuery();
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
