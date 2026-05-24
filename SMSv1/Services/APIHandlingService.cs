using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SMSv1.Constant;
using System.Text;

namespace SMSv1.Services
{
    public class APIHandlingService : IAPIHandlingService, IDisposable
    {
        private readonly HttpClient _http;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ITempDataAccessor _tempDataAccessor;
        private readonly ILogger _logger;

        public APIHandlingService(HttpClient _http, IHttpClientFactory _httpClientFactory, ITempDataAccessor _tempDataAccessor, ILoggerFactory loggerFactory)
        {
            this._httpClientFactory = _httpClientFactory;
            //_http = _httpClientFactory.CreateClient("SMSAPI");
            this._http = _http;
            this._tempDataAccessor = _tempDataAccessor;
            _logger = loggerFactory.CreateLogger("APIHandlingService");
        }

        public async Task<T> GetAsync<T>(string EndPoint)
        {
            var GUID = Guid.NewGuid().ToString();

            _logger.LogInformation("[GUID: " + GUID + "] API Getting from [URL: " + EndPoint + "]");

            try 
            {
                HttpResponseMessage Response = await _http.GetAsync(EndPoint);
                _logger.LogInformation("[GUID: " + GUID + "] HTTPResponseMessage: " + Response.StatusCode.ToString() + "]");

                // [TODO]: This will ignored when API having error code, Need to change the way of handling.
                if (Response.IsSuccessStatusCode) 
                {
                    string Content = await Response.Content.ReadAsStringAsync();
                    var DeserializeObject = JsonConvert.DeserializeObject<T>(Content); 

                    if (DeserializeObject != null)
                    {
                        _logger.LogInformation("[GUID: " + GUID + "] API Getting from [URL: " + EndPoint + "] and [Responded: " + Content + " ]");
                        return DeserializeObject;
                    }
                    else
                    {
                        return default(T);
                    }
                }
                else
                {
                    // [TODO]: Store to log
                    //SetTempDataMessage(ActionMessage.Warning, AlertType.Warning, "Get Information issues, Kindly contact Admin.");
                    return default(T);
                }
            }
            catch (Exception ex)
            {
                //SetTempDataMessage(ActionMessage.Fail, AlertType.Danger, ex.Message);
                return default(T);
            }
        }

        public async Task<T> GetJsonAsync<T>(string EndPoint, object Data)
        {
            var GUID = Guid.NewGuid().ToString();

            _logger.LogInformation("[GUID: " + GUID + "] API Getting from [URL: " + EndPoint + "]");

            try 
            {
                var JsonContent = new StringContent(JsonConvert.SerializeObject(Data), Encoding.UTF8, "application/json");
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(EndPoint),
                    Content = new StringContent(JsonConvert.SerializeObject(Data), System.Text.Encoding.UTF8, "application/json")
                };

                HttpResponseMessage Response = await _http.SendAsync(request);
                _logger.LogInformation("[GUID: " + GUID + "] HTTPResponseMessage: " + Response.StatusCode.ToString() + "]");

                // [TODO]: This will ignored when API having error code, Need to change the way of handling.
                if (Response.IsSuccessStatusCode) 
                {
                    string Content = await Response.Content.ReadAsStringAsync();
                    var DeserializeObject = JsonConvert.DeserializeObject<T>(Content); 

                    if (DeserializeObject != null)
                    {
                        _logger.LogInformation("[GUID: " + GUID + "] API Getting from [URL: " + EndPoint + "] and [Responded: " + Content + " ]");
                        return DeserializeObject;
                    }
                    else
                    {
                        return default(T);
                    }
                }
                else
                {
                    // [TODO]: Store to log
                    //SetTempDataMessage(ActionMessage.Warning, AlertType.Warning, "Get Information issues, Kindly contact Admin.");
                    return default(T);
                }
            }
            catch (Exception ex)
            {
                //SetTempDataMessage(ActionMessage.Fail, AlertType.Danger, ex.Message);
                return default(T);
            }
        }

        public async Task<T> PutAsync<T>(string EndPoint, object Data)
        {
            try
            {
                var JsonContent = new StringContent(JsonConvert.SerializeObject(Data), Encoding.UTF8, "application/json");

                HttpResponseMessage Response = await _http.PutAsync(EndPoint, JsonContent);

                if (Response.IsSuccessStatusCode)
                {
                    string content = await Response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<T>(content);
                }
                else
                {
                    return default(T);
                }
            }
            catch (Exception ex)
            {
                //SetTempDataMessage(ActionMessage.Fail, AlertType.Danger, ex.Message);
                return default(T);
            }
        }

        public async Task<T> PostAsync<T>(string EndPoint, object Data)
        {
            var GUID = Guid.NewGuid().ToString();

            try
            {
                var Settings = new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                };

                var requestParam = Newtonsoft.Json.JsonConvert.SerializeObject(Data, Settings);
                var JsonContent = new StringContent(requestParam, Encoding.UTF8, "application/json");
                string jsonString = await JsonContent.ReadAsStringAsync();

                _logger.LogInformation("[GUID: " + GUID + "] API Posting to [URL: " + EndPoint + "] with [Request Params: " + JsonConvert.SerializeObject(requestParam) + "]");

                HttpResponseMessage Response = await _http.PostAsync(EndPoint, JsonContent);
                _logger.LogInformation("[GUID: " + GUID + "] HTTPResponseMessage: " + Response.StatusCode.ToString() + "]");

                if (Response.IsSuccessStatusCode)
                {
                    string Content = await Response.Content.ReadAsStringAsync();
                    _logger.LogInformation("[GUID: " + GUID + "] API Posting to [URL: " + EndPoint + "] with [Request Params: " + JsonConvert.SerializeObject(requestParam) + "] and [Responded: " + Content + " ]");
                    return JsonConvert.DeserializeObject<T>(Content);
                }
                else
                {
                    return default(T);
                }
            }
            catch (Exception ex)
            {
                //SetTempDataMessage(ActionMessage.Fail, AlertType.Danger, ex.Message);
                _logger.LogInformation("API Posting to [URL: " + EndPoint + "] with [Request Params: " + JsonConvert.SerializeObject(Data) + "] hit Exception - " + ex + " ]");
                return default(T);
            }
        }

        public async Task<bool> DeleteAsync(string EndPoint)
        {
            try
            {
                HttpResponseMessage Response = await _http.DeleteAsync(EndPoint);

                return Response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                //SetTempDataMessage(ActionMessage.Fail, AlertType.Danger, ex.Message);
                return false;
            }
        }

        #region Handle Response Message
        public async Task<bool> HandleResponseMessage(object response)
        {
            try
            {
                if (response == null)
                {
                    //SetTempDataMessage(ActionMessage.Fail, AlertType.Danger, AlertMessage.ServerRespondingNULL);
                    return false;
                }

                var ResponseCode = response.GetType().GetProperty("ResponseCode")?.GetValue(response);
                var ResponseMsg = response.GetType().GetProperty("ResponseMsg")?.GetValue(response);
                var ResponseCodeString = ResponseCode?.ToString() ?? String.Empty;
                var ResponseMsgString = ResponseMsg?.ToString() ?? String.Empty;

                if (ResponseCodeString == RepsonseStatus.SUCCESS)
                {
                    //SetTempDataMessage(ActionMessage.Success, AlertType.Success, ResponseMsgString);
                    return true;
                }
                else
                {
                    //SetTempDataMessage(ActionMessage.Warning, AlertType.Warning, ResponseMsgString);
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private void SetTempDataMessage(ActionMessage actionMessageID, string alertType, string message)
        {
            _tempDataAccessor["ActionMessageID"] = (int)actionMessageID;
            _tempDataAccessor["AlertType"] = alertType;
            _tempDataAccessor["Message"] = message;
        }
        #endregion

        #region Dispose
        private bool disposedValue;
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: dispose managed state (managed objects)
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~APIHandlingService()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}
