using MaybeNewMethod.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;

namespace MaybeNewMethod.Data
{
    public static class DbHelper
    {
        public static User Authorize(string username, string password)
        {
            try
            {
                string sql = "SELECT u.RoleId, r.Role, u.Surname, u.Name, u.LastName From [User] u " +
                    "JOIN Role r ON r.Id = u.RoleId WHERE u.Login = @username AND u.Password = @password;";
                
                using (SqlConnection conn = Db.GetConnection()) { 
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) {
                            return new User
                            {
                                IdRole = reader.GetInt32(0),
                                Role = reader.GetString(1),
                                Surname = reader.GetString(2),
                                Name = reader.GetString(3),
                                LastName = reader.GetString(4)
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка работы с БД {ex}", "Ошибка авторизации", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return null;
        }

        public static int GetMaxId()
        {
            try
            {
                string sql = "SELECT MAX(Id) from Product;";

                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader.GetInt32(0);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка работы с БД {ex}", "Ошибка авторизации",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return -1;
        }

        public static List<Product> GetProducts()
        {
            try
            {
                var list = new List<Product>();
                string sql = @"SELECT 
                           p.Id,
                          p.Article,
                          p.ProductName,
                          p.UnitId,
                          p.Price,
                          p.SupplierId,
                          p.FabricId,
                          p.CategoryId,
                          p.Discount ,
                         p.Amount,
                          p.Description ,
                         p.Photo,
                          u.Unit,
                          s.Supplier,
                          f.Fabric,
                          c.Category
                      FROM Product p JOIN
                      Category c ON c.Id = p.CategoryId
                      JOIN Unit u ON u.Id = p.UnitId
                      JOIN Fabric f ON f.Id = p.FabricId
                      JOIN Supplier s ON s.Id = p.SupplierId";

                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Product
                            {
                                Id = reader.GetInt32(0),
                                Article = reader.GetString(1),
                                ProductName = reader.GetString(2),
                                UnitId = reader.GetInt32(3),
                                Price = reader.GetDouble(4),
                                SupplierId = reader.GetInt32(5),
                                FabricId = reader.GetInt32(6),
                                CategoryId = reader.GetInt32(7),
                                Discount = reader.GetInt32(8),
                                Amount = reader.GetInt32(9),
                                Description = reader.GetString(10),
                                Photo = reader.IsDBNull(11) ? null : reader.GetString(11),
                                Unit = reader.GetString(12),
                                Supplier = reader.GetString(13),
                                Fabric = reader.GetString(14),
                                Category = reader.GetString(15)
                            });
                        }
                        return list;
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Ошибка работы с БД {ex}", "Ошибка загрузки списка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return null;
        }

        public static List<ComboBoxItems> GetCBItems(string tableName)
        {
            try
            {
                var list = new List<ComboBoxItems>();
                string sql = $"SELECT Id,{tableName} From {tableName}";

                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {

                        while (reader.Read())
                        {
                            list.Add(new ComboBoxItems
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                            });
                        }
                        return list;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка работы с БД {ex}", "Ошибка загрузки списка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return null;
        }
    }
}
