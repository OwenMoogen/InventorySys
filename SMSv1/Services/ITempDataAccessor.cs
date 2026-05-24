namespace SMSv1.Services
{
    public interface ITempDataAccessor
    {
        object this[string key] { get; set; }
    }
}
