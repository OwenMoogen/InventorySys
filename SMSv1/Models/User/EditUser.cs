namespace SMSv1.Models.User
{
    public class EditUser
    {
        public User User { get; set; } = new User();

        public string SelectedRoles { get; set; } = string.Empty;
    }
}
