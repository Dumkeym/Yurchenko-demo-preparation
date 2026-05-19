using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DemoApp.Helpers;

namespace DemoApp.Data
{
    public class ProductRepository
    {
        static string connectionString = @"Data Source=DESKTOP-DJ6F641;Initial Catalog=DemoDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public List<Product> GetAll()
        {
            var list = new List<Product>();

            //добавлен обработчик исключений при выгрузке данных для карточек товаров
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string productsQuery = @"SELECT [ID продукта] AS Id,
                                        [Артикул] AS Article,
                                        [Название] AS Name,
                                        [Единица измерения] AS Unit,
                                        [Цена] AS Price,
                                        [Поставщик] AS Supplier,
                                        [Производитель] AS Manufacturer,
                                        [Категория] AS Category,
                                        [Скидка] AS Discount,
                                        [Количество] AS Stock,
                                        [Описание] AS Description,
                                        [Фото] AS Photo
                                        FROM [Продукты]";

                    using (SqlCommand command = new SqlCommand(productsQuery, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new Product
                                {
                                    Id = Convert.ToInt32(reader["ID"]),
                                    Article = reader["Article"].ToString(),
                                    Name = reader["Name"].ToString(),
                                    Unit = reader["Unit"].ToString(),
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    Supplier = reader["Supplier"].ToString(),
                                    Manufacturer = reader["Manufacturer"].ToString(),
                                    Category = reader["Category"].ToString(),
                                    Discount = reader["Discount"] != DBNull.Value ? Convert.ToDecimal(reader["Discount"]) : 0,
                                    Stock = Convert.ToInt32(reader["stock"]),
                                    Description = reader["Description"].ToString(),
                                    Photo = reader["Photo"].ToString()
                                });

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }

            return list;
        }
    }
}
