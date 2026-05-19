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

namespace DemoApp
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
        }

        static string connectionString = @"Data Source=DESKTOP-DJ6F641;Initial Catalog=DemoDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public AuthInfo.UserRole ParseRole(string roleName)
        {
            roleName = roleName.ToLower().Trim();

            if (string.IsNullOrWhiteSpace(roleName)) return AuthInfo.UserRole.Guest;
            else
            {
                if (roleName.Contains("администратор")) return AuthInfo.UserRole.Administrator;
                if (roleName.Contains("менеджер")) return AuthInfo.UserRole.Manager;
                if (roleName.Contains("авторизованный пользователь")) return AuthInfo.UserRole.Client;
            }

            return AuthInfo.UserRole.Guest;
        }

        private void buttonAuth_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            string password = textBoxPassword.Text.Trim();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string authQuery = @"SELECT TOP 1 [Роль] AS RoleName, CONCAT_WS(' ', TRIM([Фамилия]), TRIM([Имя]), TRIM([Отчество])) AS FIO
                            FROM [Пользователи]
                            WHERE [Логин] = @login AND [Пароль] = @password";

                    using (SqlCommand cmd = new SqlCommand(authQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string role = reader["RoleName"].ToString();
                                string fio = reader["FIO"].ToString();

                                AuthInfo.Role = ParseRole(role);
                                AuthInfo.UserName = fio;

                                //исправлена логика передачи инфы о форме авторизации 
                                var prodForm = new ProductsForm(this);
                                prodForm.Show();
                                this.Hide();
                            }
                            else MessageBox.Show("Неверный логин или пароль!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonGuest_Click(object sender, EventArgs e)
        {
            //добавлено заполнение данных о госте
            AuthInfo.Role = AuthInfo.UserRole.Guest;
            AuthInfo.UserName = "Гость";

            var prodForm = new ProductsForm(this);

            prodForm.Show();
            this.Hide();
        }

        private void AuthForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
