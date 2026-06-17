using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

// 🔧 ЗДЕСЬ МЕНЯЙ: BookStoreApp → Имя_твоего_проекта
namespace BookStoreApp
{
    public partial class ProductsForm : Form
    {
        private string userFullName;
        private string userRole;

        public ProductsForm(string fullName, string role)
        {
            InitializeComponent();
            
            userFullName = fullName;
            userRole = role;
            
            this.Text = "Список товаров";
            
            // Показываем ФИО в правом верхнем углу
            labelUser.Text = "Пользователь: " + fullName;
            
            // Показываем роль (для отладки)
            labelRole.Text = "Роль: " + role;
            
            LoadProducts();
        }

        private void LoadProducts()
        {
            // 🔧 ЗДЕСЬ МЕНЯЙ: BookStore → Название_твоей_БД
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=BookStore;Integrated Security=True;";
            
            string query = @"
                SELECT 
                    ID,
                    Name AS 'Название',
                    Category AS 'Категория',
                    Price AS 'Цена',
                    QuantityInStock AS 'Остаток',
                    Discount AS 'Скидка (%)',
                    ImagePath AS 'Фото'
                FROM Products";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridViewProducts.DataSource = table;

                    // ПОДСВЕТКА СТРОК
                    foreach (DataGridViewRow row in dataGridViewProducts.Rows)
                    {
                        if (row.IsNewRow) continue;

                        decimal discount = 0;
                        int quantity = 0;
                        
                        if (row.Cells["Скидка (%)"].Value != DBNull.Value)
                            discount = Convert.ToDecimal(row.Cells["Скидка (%)"].Value);
                        
                        if (row.Cells["Остаток"].Value != DBNull.Value)
                            quantity = Convert.ToInt32(row.Cells["Остаток"].Value);

                        // Правило 1: Нет на складе
                        if (quantity == 0)
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGray;
                        }
                        // Правило 2: Скидка > 25%
                        else if (discount > 25)
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(35, 225, 239); // #23E1EF
                        }

                        // Правило 3: Если скидка есть, показываем итоговую цену
                        if (discount > 0)
                        {
                            decimal originalPrice = Convert.ToDecimal(row.Cells["Цена"].Value);
                            decimal finalPrice = originalPrice * (1 - discount / 100);
                            
                            // Вместо цены показываем "старая -> новая"
                            row.Cells["Цена"].Value = $"{originalPrice:F2} → {finalPrice:F2}";
                            row.Cells["Цена"].Style.ForeColor = Color.Red;
                        }
                    }

                    // Настраиваем внешний вид таблицы
                    dataGridViewProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // КНОПКА "ВЫХОД"
        private void buttonLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}