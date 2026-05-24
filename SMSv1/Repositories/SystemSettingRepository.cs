using MySqlConnector;
using SMSv1.Enums;
using SMSv1.Models;
using SMSv1.Models.User;
using System.Data;

namespace SMSv1.Repositories
{
    public class SystemSettingRepository
    {
        private readonly IConfiguration _configuration;

        public SystemSettingRepository(IConfiguration configuration)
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

        public IList<SystemSetting> GetSystemSettings()
        {
            IList<SystemSetting> ret = new List<SystemSetting>();

            MySqlConnection connection = Connection;
            try {
                connection.Open();

                MySqlCommand command = new MySqlCommand("GetSystemSettings", connection);
                command.CommandType = CommandType.StoredProcedure;

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        SystemSetting setting = new SystemSetting();

                        setting.record_no = (Int64)reader["record_no"];
                        setting.category_id = reader["category_id"].ToString() ?? "";
                        setting.category_name = reader["category_name"].ToString() ?? "";
                        setting.created_by = reader["created_by"].ToString() ?? "";
                        setting.created_date = reader["created_date"].ToString() ?? "";
                        setting.last_modified_by = reader["last_modified_by"].ToString() ?? ""; // Create a TryGet ENUM for this part to control error.
                        setting.last_modified_date = reader["last_modified_date"].ToString() ?? "";
                        setting.status = reader["status"].ToString() ?? "";
                        setting.sys_group_id = reader["sys_group_id"].ToString() ?? "";
                        setting.sys_group_name = reader["sys_group_name"].ToString() ?? "";
                        setting.sys_id = reader["sys_id"].ToString() ?? "";
                        setting.sys_name = reader["sys_name"].ToString() ?? "";
                        setting.sys_value_1 = reader["sys_value_1"].ToString() ?? "";
                        setting.sys_value_2 = reader["sys_value_2"].ToString() ?? "";
                        ret.Add(setting);
                    }
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ret;
        }
    }
}
