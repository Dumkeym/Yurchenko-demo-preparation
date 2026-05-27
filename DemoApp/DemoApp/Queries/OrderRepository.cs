using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DemoApp.Data
{
    public class OrderRepository
    {
        static string connectionString = @"Data Source=DESKTOP-DJ6F641;Initial Catalog=DemoDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public List<Order> GetAll()
        {
            var list = new List<Order>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM [Заказы]";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Order
                            {
                                Id = Convert.ToInt32(reader["ID заказа"]),
                                Article = reader["Артикул"].ToString(),
                                OrderDate = Convert.ToDateTime(reader["Дата заказа"]),
                                DeliveryDate = Convert.ToDateTime(reader["Дата доставки"]),
                                PUPId = Convert.ToInt32(reader["ID ПВЗ"]),
                                Status = reader["Статус"].ToString(),
                                UserSurname = reader["Фамилия клиента"].ToString(),
                                UserName = reader["Имя клиента"].ToString(),
                                UserPatronymic = reader["Отчество клиента"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки заказов: " + ex.Message); }
            return list;
        }

        public void Add(Order o)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO [Заказы] ([Артикул], [Дата заказа], [Дата доставки], [ID ПВЗ], [Статус], [Фамилия клиента], [Имя клиента], [Код получения]) 
                                VALUES (@art, @od, @dd, @pup, @st, @f, @n, @code)";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@art", o.Article);
                    cmd.Parameters.AddWithValue("@od", o.OrderDate);
                    cmd.Parameters.AddWithValue("@dd", o.DeliveryDate);
                    cmd.Parameters.AddWithValue("@pup", o.PUPId);
                    cmd.Parameters.AddWithValue("@st", o.Status);
                    cmd.Parameters.AddWithValue("@f", o.UserSurname);
                    cmd.Parameters.AddWithValue("@n", o.UserName);
                    cmd.Parameters.AddWithValue("@code", new Random().Next(999, 100000));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Order o)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"UPDATE [Заказы] SET [Артикул]=@art, [Дата доставки]=@dd, [ID ПВЗ]=@pup, [Статус]=@st WHERE [ID заказа]=@id";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", o.Id);
                    cmd.Parameters.AddWithValue("@art", o.Article);
                    cmd.Parameters.AddWithValue("@dd", o.DeliveryDate);
                    cmd.Parameters.AddWithValue("@pup", o.PUPId);
                    cmd.Parameters.AddWithValue("@st", o.Status);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM [Заказы] WHERE [ID заказа] = @id";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<PickUpPoint> GetPoints()
        {
            var list = new List<PickUpPoint>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM [ПВЗ]";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new PickUpPoint
                        {
                            Id = (int)r["ID ПВЗ"],
                            Index = (int)r["Индекс"],
                            City = r["Город"].ToString(),
                            Street = r["Адрес"].ToString(),
                            HouseNumber = (int)r["Дом"]
                        });
                    }
                }
            }
            return list;
        }


        public List<string> GetStatuses()
        {
            var list = new List<string>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT DISTINCT [Статус] FROM [Заказы]";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(r[0].ToString());
                }
            }
            return list;
        }
    }
}