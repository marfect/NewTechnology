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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Новые_технологии
{
    public partial class AddDataForm : Form
    {
        string ConnectionString = @"Data Source=0-206-21\SQLEXPRESS;Initial Catalog=Khlyustov_21_2026;Integrated Security=True;TrustServerCertificate=True";
        public AddDataForm()
        {
            InitializeComponent();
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
            }
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(ConnectionString))
                {
                    Connection.Open();
                    string AddQuery = @"insert into Заявка (ID_партнера, ID_продукции, Количество_продукции) values (@pId, @prId, @count)";
                    SqlCommand Cmd = new SqlCommand(AddQuery, Connection);
                    Cmd.Parameters.AddWithValue("@pId", PartnerCmb.SelectedValue);
                    Cmd.Parameters.AddWithValue("@prId", ProductCmb.SelectedValue);
                    Cmd.Parameters.AddWithValue("@count", KolvoNum.Value);
                    Cmd.ExecuteNonQuery();
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message);
            }
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
