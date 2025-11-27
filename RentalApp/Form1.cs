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
using System.Xml.Linq;

namespace RentalApp
{
    public partial class Form1 : Form
    {
        private string connectionString = "Data Source=DESKTOP-K28955M\\SQLEXPRESS;Initial Catalog=RentalDb;Integrated Security=True";

        private BindingSource bindingSourceEquipment = new BindingSource();
        private BindingSource bindingSourceClients = new BindingSource();
        private BindingSource bindingSourceRentals = new BindingSource();

        public Form1()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadEquipment();
            LoadClients();
            LoadRentals();
            LoadEquipmentComboBox();
            LoadClientComboBox();

            cbCategory.Items.AddRange(new string[] { "Электроинструмент", "Фото/Видео", "Строительный", "Садовый" });
            cbFilterCategory.Items.Add("Все категории");
            cbFilterCategory.Items.AddRange(new string[] { "Электроинструмент", "Фото/Видео", "Строительный", "Садовый" });
            cbFilterCategory.SelectedIndex = 0;
        }

       

        private void LoadEquipment()
        {
            try
            {
                string query = "SELECT * FROM Equipment";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    bindingSourceEquipment.DataSource = table;
                    dgEquip.DataSource = bindingSourceEquipment;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки оборудования: " + ex.Message);
            }
        }

        private void btnAddEquip_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Введите название оборудования.");
                return;
            }

            if (!decimal.TryParse(tbPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену.");
                return;
            }

            if (string.IsNullOrWhiteSpace(cbCategory.Text))
            {
                MessageBox.Show("Выберите категорию.");
                return;
            }

            try
            {
                string query = @"INSERT INTO Equipment (Name, Category, DailyPrice, IsActive) 
                               VALUES (@Name, @Category, @DailyPrice, @IsActive)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", tbName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Category", cbCategory.Text);
                    cmd.Parameters.AddWithValue("@DailyPrice", price);
                    cmd.Parameters.AddWithValue("@IsActive", chkActive.Checked);

                    cmd.ExecuteNonQuery();
                    LoadEquipment();
                    ClearEquipmentFields();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) 
                    MessageBox.Show("Оборудование с таким названием уже существует.");
                else
                    MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        private void btnEditEquip_Click(object sender, EventArgs e)
        {
            if (bindingSourceEquipment.Current == null) return;

            var row = (DataRowView)bindingSourceEquipment.Current;
            int equipmentId = (int)row["EquipmentID"];

            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Введите название оборудования.");
                return;
            }

            if (!decimal.TryParse(tbPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену.");
                return;
            }

            try
            {
                string query = @"UPDATE Equipment SET Name = @Name, Category = @Category, 
                               DailyPrice = @DailyPrice, IsActive = @IsActive 
                               WHERE EquipmentID = @EquipmentID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", tbName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Category", cbCategory.Text);
                    cmd.Parameters.AddWithValue("@DailyPrice", price);
                    cmd.Parameters.AddWithValue("@IsActive", chkActive.Checked);
                    cmd.Parameters.AddWithValue("@EquipmentID", equipmentId);

                    cmd.ExecuteNonQuery();
                    LoadEquipment();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                    MessageBox.Show("Оборудование с таким названием уже существует.");
                else
                    MessageBox.Show("Ошибка редактирования: " + ex.Message);
            }
        }

        private void btnDeleteEquip_Click(object sender, EventArgs e)
        {
            if (bindingSourceEquipment.Current == null) return;

            var row = (DataRowView)bindingSourceEquipment.Current;
            int equipmentId = (int)row["EquipmentID"];
            string equipmentName = row["Name"].ToString();

            if (MessageBox.Show($"Удалить оборудование '{equipmentName}'?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM Equipment WHERE EquipmentID = @EquipmentID";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@EquipmentID", equipmentId);
                        cmd.ExecuteNonQuery();
                        LoadEquipment();
                        ClearEquipmentFields();
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
                }
            }
        }

        private void btnRefreshEquip_Click(object sender, EventArgs e)
        {
            LoadEquipment();
        }

        private void dgEquip_SelectionChanged(object sender, EventArgs e)
        {
            if (bindingSourceEquipment.Current != null)
            {
                var row = (DataRowView)bindingSourceEquipment.Current;
                tbName.Text = row["Name"].ToString();
                tbPrice.Text = row["DailyPrice"].ToString();
                cbCategory.Text = row["Category"].ToString();
                chkActive.Checked = (bool)row["IsActive"];
            }
        }

        private void ClearEquipmentFields()
        {
            tbName.Clear();
            tbPrice.Clear();
            cbCategory.SelectedIndex = -1;
            chkActive.Checked = true;
        }

        private void btnFilterCategory_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT * FROM Equipment WHERE 1=1";
                if (cbFilterCategory.SelectedIndex > 0)
                {
                    query += " AND Category = @Category";
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    if (cbFilterCategory.SelectedIndex > 0)
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@Category", cbFilterCategory.Text);
                    }

                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    bindingSourceEquipment.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка фильтрации: " + ex.Message);
            }
        }

       

       

        private void LoadClients()
        {
            try
            {
                string query = "SELECT * FROM Client";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    bindingSourceClients.DataSource = table;
                    dgClients.DataSource = bindingSourceClients;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message);
            }
        }

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbFullName.Text))
            {
                MessageBox.Show("Введите ФИО клиента.");
                return;
            }

            try
            {
                string query = @"INSERT INTO Client (FullName, Phone, DocNumber) 
                               VALUES (@FullName, @Phone, @DocNumber)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FullName", tbFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(tbPhone.Text) ? (object)DBNull.Value : tbPhone.Text);
                    cmd.Parameters.AddWithValue("@DocNumber", string.IsNullOrWhiteSpace(tbDocNumber.Text) ? (object)DBNull.Value : tbDocNumber.Text);

                    cmd.ExecuteNonQuery();
                    LoadClients();
                    ClearClientFields();
                    LoadClientComboBox();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления клиента: " + ex.Message);
            }
        }

        private void btnEditClient_Click(object sender, EventArgs e)
        {
            if (bindingSourceClients.Current == null) return;

            var row = (DataRowView)bindingSourceClients.Current;
            int clientId = (int)row["ClientID"];

            if (string.IsNullOrWhiteSpace(tbFullName.Text))
            {
                MessageBox.Show("Введите ФИО клиента.");
                return;
            }

            try
            {
                string query = @"UPDATE Client SET FullName = @FullName, Phone = @Phone, 
                               DocNumber = @DocNumber WHERE ClientID = @ClientID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FullName", tbFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(tbPhone.Text) ? (object)DBNull.Value : tbPhone.Text);
                    cmd.Parameters.AddWithValue("@DocNumber", string.IsNullOrWhiteSpace(tbDocNumber.Text) ? (object)DBNull.Value : tbDocNumber.Text);
                    cmd.Parameters.AddWithValue("@ClientID", clientId);

                    cmd.ExecuteNonQuery();
                    LoadClients();
                    LoadClientComboBox();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка редактирования клиента: " + ex.Message);
            }
        }

        private void btnDeleteClient_Click(object sender, EventArgs e)
        {
            if (bindingSourceClients.Current == null) return;

            var row = (DataRowView)bindingSourceClients.Current;
            int clientId = (int)row["ClientID"];
            string clientName = row["FullName"].ToString();

            if (MessageBox.Show($"Удалить клиента '{clientName}'?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM Client WHERE ClientID = @ClientID";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@ClientID", clientId);
                        cmd.ExecuteNonQuery();
                        LoadClients();
                        ClearClientFields();
                        LoadClientComboBox();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
                }
            }
        }

        private void btnRefreshClients_Click(object sender, EventArgs e)
        {
            LoadClients();
        }

        private void btnSearchClient_Click(object sender, EventArgs e)
        {
            try
            {
                string searchText = tbSearchClient.Text.Trim();
                string query = @"SELECT * FROM Client 
                               WHERE FullName LIKE @Search OR Phone LIKE @Search 
                               OR DocNumber LIKE @Search";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@Search", "%" + searchText + "%");

                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    bindingSourceClients.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message);
            }
        }

        private void dgClients_SelectionChanged(object sender, EventArgs e)
        {
            if (bindingSourceClients.Current != null)
            {
                var row = (DataRowView)bindingSourceClients.Current;
                tbFullName.Text = row["FullName"].ToString();
                tbPhone.Text = row["Phone"]?.ToString() ?? "";
                tbDocNumber.Text = row["DocNumber"]?.ToString() ?? "";
            }
        }

        private void ClearClientFields()
        {
            tbFullName.Clear();
            tbPhone.Clear();
            tbDocNumber.Clear();
        }

       



        private void LoadRentals()
        {
            try
            {
                string query = "SELECT * FROM RentalsView ORDER BY RentDate DESC";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    bindingSourceRentals.DataSource = table;
                    dgRental.DataSource = bindingSourceRentals;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки прокатов: " + ex.Message);
            }
        }

        private void LoadEquipmentComboBox()
        {
            try
            {
                string query = @"SELECT EquipmentID, Name FROM Equipment 
                               WHERE IsActive = 1 AND EquipmentID NOT IN 
                               (SELECT EquipmentID FROM Rental WHERE ReturnDate IS NULL)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    cbEquip.DataSource = table;
                    cbEquip.DisplayMember = "Name";
                    cbEquip.ValueMember = "EquipmentID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки оборудования: " + ex.Message);
            }
        }

        private void LoadClientComboBox()
        {
            try
            {
                string query = "SELECT ClientID, FullName FROM Client";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    cbClient.DataSource = table;
                    cbClient.DisplayMember = "FullName";
                    cbClient.ValueMember = "ClientID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message);
            }
        }

        private void btnRent_Click(object sender, EventArgs e)
        {
            if (cbEquip.SelectedValue == null || cbClient.SelectedValue == null)
            {
                MessageBox.Show("Выберите оборудование и клиента.");
                return;
            }

            try
            {
                string priceQuery = "SELECT DailyPrice FROM Equipment WHERE EquipmentID = @EquipmentID";
                decimal dailyPrice = 0;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand priceCmd = new SqlCommand(priceQuery, conn);
                    priceCmd.Parameters.AddWithValue("@EquipmentID", (int)cbEquip.SelectedValue);
                    dailyPrice = (decimal)priceCmd.ExecuteScalar();
                }

                string query = @"INSERT INTO Rental (EquipmentID, ClientID, RentDate, DailyPriceAtRent) 
                               VALUES (@EquipmentID, @ClientID, @RentDate, @DailyPriceAtRent)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@EquipmentID", (int)cbEquip.SelectedValue);
                    cmd.Parameters.AddWithValue("@ClientID", (int)cbClient.SelectedValue);
                    cmd.Parameters.AddWithValue("@RentDate", dpRent.Value.Date);
                    cmd.Parameters.AddWithValue("@DailyPriceAtRent", dailyPrice);

                    cmd.ExecuteNonQuery();
                    LoadRentals();
                    LoadEquipmentComboBox(); 
                    MessageBox.Show("Оборудование выдано в прокат.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка выдачи оборудования: " + ex.Message);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (bindingSourceRentals.Current == null)
            {
                MessageBox.Show("Выберите запись о прокате для возврата.");
                return;
            }

            var row = (DataRowView)bindingSourceRentals.Current;

            if (row["ReturnDate"] != DBNull.Value)
            {
                MessageBox.Show("Это оборудование уже возвращено.");
                return;
            }

            if (dpReturn.Value < (DateTime)row["RentDate"])
            {
                MessageBox.Show("Дата возврата не может быть раньше даты выдачи.");
                return;
            }

            try
            {
                string query = "UPDATE Rental SET ReturnDate = @ReturnDate WHERE RentalID = @RentalID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ReturnDate", dpReturn.Value.Date);
                    cmd.Parameters.AddWithValue("@RentalID", (int)row["RentalID"]);

                    cmd.ExecuteNonQuery();
                    LoadRentals();
                    LoadEquipmentComboBox(); 

                    int days = (dpReturn.Value.Date - (DateTime)row["RentDate"]).Days;
                    decimal total = days * (decimal)row["DailyPriceAtRent"];

                    MessageBox.Show($"Оборудование возвращено.\nСумма к оплате: {total:C} ({days} дней)");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка возврата оборудования: " + ex.Message);
            }
        }

        private void btnRefreshRental_Click(object sender, EventArgs e)
        {
            LoadRentals();
        }

        private void dgRental_SelectionChanged(object sender, EventArgs e)
        {
            if (bindingSourceRentals.Current != null)
            {
                var row = (DataRowView)bindingSourceRentals.Current;
                if (row["ReturnDate"] == DBNull.Value)
                {
                    dpReturn.Value = DateTime.Today;
                }
            }
        }

      
    }
}
