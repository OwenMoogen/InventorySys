namespace SMSv1.Services
{
    public interface IAPIHandlingServiceV2
    {
        Task<string> GetJsonAsync(string EndPoint, object Data);

        Task<T?> GetJsonAsync<T>(string EndPoint, object Data);

        Task<string> GetJsonAsync(string EndPoint);

        Task<string> PostAsync(string EndPoint, object Data);
    }
}
