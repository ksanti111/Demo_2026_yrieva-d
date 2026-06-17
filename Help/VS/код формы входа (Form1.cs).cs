using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

// 🔧 ЗДЕСЬ МЕНЯЙ: BookStoreApp → Имя_твоего_проекта
namespace BookStoreApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Авторизация";
        }

        // КНОПКА "ВОЙТИ"
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            // 🔧 ЗДЕСЬ МЕНЯЙ: BookStore → Название_твоей_БД
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=BookStore;Integrated Security=True;";

            string login = textBoxLogin.Text;
            string password = textBoxPassword.Text;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    string query = "SELECT FullName, Role FROM Users WHERE Login = @Login AND Password = @Password";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Login", login);
                    cmd.Parameters.AddWithValue("@Password", password);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string fullName = reader["FullName"].ToString();
                        string role = reader["Role"].ToString();

                        ProductsForm productsForm = new ProductsForm(fullName, role);
                        this.Hide();
                        productsForm.ShowDialog();
                        this.Show();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!", "Ошибка", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message, "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // КНОПКА "ВОЙТИ КАК ГОСТЬ"
        private void buttonGuest_Click(object sender, EventArgs e)
        {
            ProductsForm productsForm = new ProductsForm("Гость", "Гость");
            this.Hide();
            productsForm.ShowDialog();
            this.Show();
        }
    }
}