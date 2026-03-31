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
    public partial class EditZayavkaForm : Form
    {
        int CurrentId;
        string ConnectionString = @"Data Source=0-206-21\SQLEXPRESS;Initial Catalog=Khlyustov_21_2026;Integrated Security=True;TrustServerCertificate=True";
        public EditZayavkaForm(int Id, string Partner, string Product, int Count)
        {
            InitializeComponent();
            CurrentId = Id;
            using (SqlConnection Connection = new SqlConnection(ConnectionString))
            {
                SqlDataAdapter AdPartner = new SqlDataAdapter("Select ID_Партнера, Наименование_партнера from Партнер", Connection);
                DataTable DtPartner = new DataTable();
                AdPartner.Fill(DtPartner);
                PartnerCmb.DataSource = DtPartner;
                PartnerCmb.DisplayMember = "Наименование_партнера";
                PartnerCmb.ValueMember = "ID_партнера";

                SqlDataAdapter AdProduct = new SqlDataAdapter("Select ID_продукции, Наименование_продукции from Продукция", Connection);
                DataTable DtProduct = new DataTable();
                AdProduct.Fill(DtProduct);
                ProductCmb.DataSource = DtProduct;
                ProductCmb.DisplayMember = "Наименование_продукции";
                ProductCmb.ValueMember = "ID_продукции";

                PartnerCmb.Text = Partner;
                ProductCmb.Text = Product;
                KolvoNum.Value = Count;
            }
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(ConnectionString))
                {
                    Connection.Open();
                    string UpdateQuery = @"update Заявка set ID_партнера = @pId, ID_продукции = @prId, Количество_продукции = @count
                    where ID_заявки = @Id";
                    SqlCommand Cmd = new SqlCommand(UpdateQuery, Connection);
                    Cmd.Parameters.AddWithValue("@pId", PartnerCmb.SelectedValue);
                    Cmd.Parameters.AddWithValue("@prId", ProductCmb.SelectedValue);
                    Cmd.Parameters.AddWithValue("@count", KolvoNum.Value);
                    Cmd.Parameters.AddWithValue("@Id", CurrentId);
                    Cmd.ExecuteNonQuery();
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
