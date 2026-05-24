using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using Newtonsoft.Json.Linq;
using SMSv1.Enums;
using SMSv1.Models.User;
using System.Data;
using System.Globalization;
using System.Reflection.Emit;
using static System.Net.WebRequestMethods;

namespace SMSv1.Repositories
{
    public class LoginRepository
    {
        private readonly IConfiguration _configuration;

        public LoginRepository(IConfiguration configuration)
        {
            this._configuration = configuration;
        }

        public MySqlConnection Connection
        {
            get
            {
                return new MySqlConnection(_configuration.GetConnectionString("ApplicationDbContextConnection"));
            }
        }

        public  bool CheckStaffAccessible(string email, string staffCode)
        {
            var staffAccessilbleList = GetAllUserStaffAccessibleList();

            return staffAccessilbleList.Where(x => x.Username == email && x.StaffCode == staffCode).Any();
        }

        private IList<UserStaffAccessible> GetAllUserStaffAccessibleList()
        {
            string sQuery = @"SELECT * FROM user_staff_accessible;";

            List<UserStaffAccessible> userStaffAccessibleList = new List<UserStaffAccessible>();

            MySqlConnection connection = Connection;
            connection.Open();

            MySqlCommand command = new MySqlCommand(sQuery, connection);
            command.CommandType = CommandType.Text;

            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    UserStaffAccessible userStaffAccessible = new UserStaffAccessible();

                    userStaffAccessible.Username = reader["username"].ToString() ?? "";
                    userStaffAccessible.StaffCode = reader["staff_code"].ToString() ?? "";
                    userStaffAccessible.UserID = reader["user_id"].ToString() ?? "";

                    userStaffAccessibleList.Add(userStaffAccessible);
                }
            }

            connection.Close();

            return userStaffAccessibleList;
        }

        public (string,bool) UpdateUserOTP(string username)
        {
            bool IsSuccess = false;
            string OTP = new Random().Next(0, 999999).ToString("D6");

            IFormatProvider culture = new CultureInfo("en-US", true);
            DateTime dt = DateTime.Now;
            var OTPRequestDateTime = String.Format("{0:s}", dt);

            MySqlConnection connection = Connection;
            MySqlTransaction tr = null;

            try
            {
                connection.Open();
                tr = connection.BeginTransaction();

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = connection;
                cmd.Transaction = tr;

                cmd.CommandText = @"Update AspNetUsers " +
                                 "SET " +
                                 "  OTP = '" + OTP + "', " +
                                 "  OTPRequestDateTime = '" + OTPRequestDateTime + "' " +
                                 "WHERE " +
                                 "  AspNetUsers.username = '" + username + "'";

                cmd.ExecuteNonQuery();

                tr.Commit();
                IsSuccess = true;
            }
            catch (MySqlException ex)
            {
                tr.Rollback();
            }
            finally
            {
                if (connection != null)
                    connection.Close();
            }
            
            return (OTP, IsSuccess);
        }

    }
}
