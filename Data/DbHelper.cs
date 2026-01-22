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
                string sql = "SELECT u.RoleId, r.Role, u.Surname, u.Name, u.LastName From User u " +
                    "JOIN Role r ON r.Id = u.RoleId WHERE u.Login = @username AND u.Password = @password;";
                
                using (SqlConnection conn = new SqlConnection(sql)) { 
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
            catch {
                MessageBox.Show("Ошибка работы с БД", "Ошибка авторизации", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return null;
        }
    }
}
