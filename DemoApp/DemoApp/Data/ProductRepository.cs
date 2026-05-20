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

        public void Add(Product product)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string addQuery = @"INSERT INTO [Продукты] 
                                        ([Артикул], [Название], [Единица измерения], [Цена], [Поставщик], 
                                        [Производитель], [Категория], [Скидка], [Количество], [Описание], [Фото]) 
                                        VALUES 
                                        (@Article, @Name, @Unit, @Price, @Supplier, 
                                        @Manufacturer, @Category, @Discount, @Stock, @Description, @Photo)";

                    using (SqlCommand command = new SqlCommand(addQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Article", product.Article);
                        command.Parameters.AddWithValue("@Name", product.Name);
                        command.Parameters.AddWithValue("@Unit", product.Unit ?? "шт.");
                        command.Parameters.AddWithValue("@Price", product.Price);
                        command.Parameters.AddWithValue("@Supplier", product.Supplier);
                        command.Parameters.AddWithValue("@Manufacturer", product.Manufacturer);
                        command.Parameters.AddWithValue("@Category", product.Category);
                        command.Parameters.AddWithValue("@Discount", product.Discount);
                        command.Parameters.AddWithValue("@Stock", product.Stock);
                        command.Parameters.AddWithValue("@Description", product.Description ?? "");
                        command.Parameters.AddWithValue("@Photo", product.Photo ?? "");

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления данных: " + ex.Message);
                throw;
            }
        }

        public void Update(Product product)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string updateQuery = @"UPDATE [Продукты] SET 
                                    [Артикул] = @Article, 
                                    [Название] = @Name, 
                                    [Единица измерения] = @Unit, 
                                    [Цена] = @Price, 
                                    [Поставщик] = @Supplier, 
                                    [Производитель] = @Manufacturer, 
                                    [Категория] = @Category, 
                                    [Скидка] = @Discount, 
                                    [Количество] = @Stock, 
                                    [Описание] = @Description, 
                                    [Фото] = @Photo 
                                    WHERE [ID продукта] = @Id";

                    using (SqlCommand command = new SqlCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Id", product.Id);
                        command.Parameters.AddWithValue("@Article", product.Article);
                        command.Parameters.AddWithValue("@Name", product.Name);
                        command.Parameters.AddWithValue("@Unit", product.Unit ?? "шт.");
                        command.Parameters.AddWithValue("@Price", product.Price);
                        command.Parameters.AddWithValue("@Supplier", product.Supplier);
                        command.Parameters.AddWithValue("@Manufacturer", product.Manufacturer);
                        command.Parameters.AddWithValue("@Category", product.Category);
                        command.Parameters.AddWithValue("@Discount", product.Discount);
                        command.Parameters.AddWithValue("@Stock", product.Stock);
                        command.Parameters.AddWithValue("@Description", product.Description ?? "");
                        command.Parameters.AddWithValue("@Photo", product.Photo ?? "");

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления данных: " + ex.Message);
                throw;
            }
        }

        //проверка на наличие товара хотя бы в 1 заказе
        public bool IsInOrder(int productId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string checkQuery = "SELECT COUNT(*) FROM [Позиции заказа] WHERE [ID продукта] = @Id";

                    using (SqlCommand command = new SqlCommand(checkQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Id", productId);
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка проверки связей товара: " + ex.Message);
                return true;
            }
        }

        public void Delete(int productId)
        {
            if (IsInOrder(productId))
            {
                MessageBox.Show("Этот товар нельзя удалить, так как он присутствует в оформленных заказах.",
                                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string deleteQuery = "DELETE FROM [Продукты] WHERE [ID продукта] = @Id";

                    using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Id", productId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }
 
        //ниже 2 метода для выборки уникальных названий категорий и производителей
        //чтобы было проще добавлять/редактировать товары
        public List<string> GetUniqueCategories()
        {
            var list = new List<string>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                
                string query = "SELECT DISTINCT [Категория] FROM [Продукты] WHERE [Категория] IS NOT NULL ORDER BY [Категория]";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read()) list.Add(reader[0].ToString());
                    }
                }
            }
            return list;
        }

        public List<string> GetUniqueManufacturers()
        {
            var list = new List<string>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT DISTINCT [Производитель] FROM [Продукты] WHERE [Производитель] IS NOT NULL ORDER BY [Производитель]";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read()) list.Add(reader[0].ToString());
                    }
                }
            }
            return list;
        }
    }
}
