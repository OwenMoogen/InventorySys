using MySqlConnector;
using System.Data;
using SMSv1.Models.User;
using SMSv1.Enums;

namespace SMSv1.Repositories
{
    public class UserRepository
    {
        private readonly IConfiguration _configuration;

        public UserRepository(IConfiguration configuration)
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

        public IList<RoleSelection> GetRoles(bool IsDeveloper)
        {
            string sQuery = (IsDeveloper == true)
                                ? @"SELECT " +
                                "   ID,  " +
                                "   Name  " +
                                "FROM  " +
                                "   AspNetRoles " +
                                "Order By AspNetRoles.Order"
                                : @"SELECT " +
                                "   ID,  " +
                                "   Name  " +
                                "FROM  " +
                                "   AspNetRoles " +
                                "WHERE " +
                                "   AspNetRoles.Order > 0 " +
                                "Order By AspNetRoles.Order";

            List<RoleSelection> UserRole_List = new List<RoleSelection>();

            MySqlConnection connection = Connection;
            connection.Open();

            MySqlCommand command = new MySqlCommand(sQuery, connection);
            command.CommandType = CommandType.Text;

            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    RoleSelection userRole = new RoleSelection();

                    userRole.ID = reader["ID"].ToString() ?? "";
                    userRole.Name = reader["Name"].ToString() ?? "";

                    UserRole_List.Add(userRole);
                }
            }

            connection.Close();

            return UserRole_List;
        }

        public bool UpdateUserRole(string userID, List<string> Roles)
        {
            bool IsSuccess = false;

            MySqlConnection connection = Connection;
            MySqlTransaction tr = null;

            try
            {
                connection.Open();
                tr = connection.BeginTransaction();

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = connection;
                cmd.Transaction = tr;

                cmd.CommandText = @"Delete From AspNetUserRoles " +
                                 "WHERE " +
                                 "  (AspNetUserRoles.UserId = '" + userID + "')";

                cmd.ExecuteNonQuery();

                foreach (var role in Roles)
                {
                    cmd.CommandText = @"INSERT INTO AspNetUserRoles " +
                                     " ( " +
                                     "  UserID, " +
                                     "  RoleID " +
                                     " ) " +
                                     "VALUES " +
                                     " ( '" +
                                     userID +
                                     "', '" +
                                     role +
                                     "' )";

                    cmd.ExecuteNonQuery();
                }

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

            return IsSuccess;
        }

        public bool UpdateUser(User user)
        {
            bool IsSuccess = false;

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
                                 "  PhoneNumber = '" + user.PhoneNumber + "', " +
                                 "  FullName = '" + user.FullName + "', " +
                                 "  StatusID = '" + (int)user.StatusID + "', " +
                                 "  BranchUUID = '" + user.BranchUUID + "' " +
                                 "WHERE " +
                                 "  AspNetUsers.ID = '" + user.ID + "'";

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

            return IsSuccess;
        }

        public IList<User> GetAllUsers(bool IsDeveloper)
        {
            IList<User> userList = new List<User>();

            MySqlConnection connection = Connection;

            try{
                connection.Open();

                MySqlCommand command = new MySqlCommand("GetAllUsers", connection);
                command.Parameters.AddWithValue("@IsDeveloper", IsDeveloper);
                command.CommandType = CommandType.StoredProcedure;

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        User user = new User();

                        user.ID = reader["Id"].ToString() ?? "";
                        user.FullName = reader["FullName"].ToString() ?? "";
                        user.Username = reader["Username"].ToString() ?? "";
                        user.Email = reader["Email"].ToString() ?? "";
                        user.PhoneNumber = reader["PhoneNumber"].ToString() ?? "";
                        user.StatusID = (UserStatus)reader["StatusID"]; // Create a TryGet ENUM for this part to control error.
                        user.EmailConfirmed = (bool)reader["EmailConfirmed"];
                        user.BranchUUID = reader["BranchUUID"].ToString() ?? "";
                        userList.Add(user);
                    }
                }

                connection.Close();
            }
            catch (Exception ex) 
            {
                throw;
            }

            return userList;
        }

        public IList<UserRoles> GetAllUserRoles()
        {
            IList<UserRoles> userRolesList = new List<UserRoles>();

            MySqlConnection connection = Connection;
            connection.Open();

            MySqlCommand command = new MySqlCommand("GetAllUserRoles", connection);
            command.CommandType = CommandType.StoredProcedure;

            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    UserRoles userRoles = new UserRoles();

                    userRoles.UserID = reader["UserID"].ToString();
                    userRoles.RoleID = reader["RoleID"].ToString() ?? "";

                    userRolesList.Add(userRoles);
                }
            }

            connection.Close();

            return userRolesList;
        }

        public User GetUserByID(string ID)
        {
            User user = new User();

            MySqlConnection connection = Connection;
            connection.Open();

            MySqlCommand command = new MySqlCommand("GetUserByID", connection);
            command.Parameters.AddWithValue("@UserID", ID);
            command.CommandType = CommandType.StoredProcedure;

            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    user.ID = reader["Id"].ToString();
                    user.FullName = reader["FullName"].ToString() ?? "";
                    user.Username = reader["UserName"].ToString() ?? "";
                    user.Email = reader["Email"].ToString() ?? "";
                    user.PhoneNumber = reader["PhoneNumber"].ToString() ?? "";
                    user.StatusID = (UserStatus)reader["StatusID"]; // Create a TryGet ENUM for this part to control error.
                    user.BranchUUID  = reader["BranchUUID"].ToString() ?? "";
                }
            }

            connection.Close();

            return user;
        }

        public IList<RoleSelection> GetStaffList(string UserID, bool IsGrabAll = false)
        {
            string sQuery = string.Empty;

            if (IsGrabAll)
            {
                sQuery = @"SELECT * FROM staff_setting";

            }
            else
            {
                sQuery = @"SELECT * FROM staff_setting WHERE staff_code NOT IN (SELECT staff_code FROM user_staff_accessible WHERE user_id != '" + UserID + "' );";
            }

            List<RoleSelection> StaffList = new List<RoleSelection>();

            MySqlConnection connection = Connection;
            connection.Open();

            MySqlCommand command = new MySqlCommand(sQuery, connection);
            command.CommandType = CommandType.Text;

            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    RoleSelection userRole = new RoleSelection();

                    userRole.ID = reader["staff_code"].ToString() ?? "";
                    userRole.Name = reader["staff_name"].ToString() ?? "";

                    StaffList.Add(userRole);
                }
            }

            connection.Close();

            return StaffList;
        }

        public bool UpdateUserStaffAccessible(string username, List<string> staffList, string userID)
        {
            bool IsSuccess = false;

            MySqlConnection connection = Connection;
            MySqlTransaction tr = null;

            try
            {
                connection.Open();
                tr = connection.BeginTransaction();

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = connection;
                cmd.Transaction = tr;

                cmd.CommandText = @"Delete From user_staff_accessible " +
                                 "WHERE " +
                                 "  (user_staff_accessible.user_id = '" + userID + "')";

                cmd.ExecuteNonQuery();

                foreach (var staff in staffList)
                {
                    cmd.CommandText = @"INSERT INTO user_staff_accessible " +
                                     " ( " +
                                     "  username, " +
                                     "  staff_code, " +
                                     "  user_id " +
                                     " ) " +
                                     "VALUES " +
                                     " ( '" +
                                     username +
                                     "', '" +
                                     staff +
                                     "', '" +
                                     userID +
                                     "' )";

                    cmd.ExecuteNonQuery();
                }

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

            return IsSuccess;
        }

        public IList<UserStaffAccessible> GetAllUserStaffAccessibleList()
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

        public bool CheckIfUserExist(string username, string email)
        {
            bool isUserExist = true; 

            MySqlConnection connection = Connection;
            connection.Open();

            MySqlCommand command = new MySqlCommand("CheckIfUserExist", connection);
            command.Parameters.AddWithValue("@Username", username);
            command.Parameters.AddWithValue("@Email", email);
            command.CommandType = CommandType.StoredProcedure;

            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    isUserExist = Convert.ToBoolean((int)reader["IsUserExist"]);
                }
            }

            connection.Close();

            return isUserExist;
        }
    }
}
