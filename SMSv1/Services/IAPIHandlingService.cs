using Microsoft.AspNetCore.Mvc;
using SMSv1.Constant;
using SMSv1.Models;

namespace SMSv1.Services
{
    public interface IAPIHandlingService
    {
        public Task<T> GetAsync<T>(string EndPoint);
        public Task<T> GetJsonAsync<T>(string EndPoint, object Data);
        public Task<T> PutAsync<T>(string EndPoint, object Data);
        public Task<T> PostAsync<T>(string EndPoint, object Data);
        public Task<bool> DeleteAsync(string EndPoint);
        public Task<bool> HandleResponseMessage(object response);
    }
}
