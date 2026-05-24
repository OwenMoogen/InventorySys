namespace SMSv1.Models
{
    public class SystemSetting
    {
        public Int64 record_no { get; set;}
        public string category_id { get; set;}
        public string category_name { get; set; }
        public string created_by { get; set; }
        public string created_date { get; set; }
        public string last_modified_by { get; set; }
        public string last_modified_date { get; set; }
        public string status { get; set; }
        public string sys_group_id { get; set; }
        public string sys_group_name { get; set; }
        public string sys_id { get; set; }
        public string sys_name { get; set; }
        public string sys_value_1 { get; set; }
        public string sys_value_2 { get; set; }
    }
}
