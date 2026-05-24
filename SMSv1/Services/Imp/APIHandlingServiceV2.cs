using Newtonsoft.Json;
using static System.Net.WebRequestMethods;
using System.Text;
using Newtonsoft.Json.Serialization;

namespace SMSv1.Services.Imp
{
    public class APIHandlingServiceV2: IAPIHandlingServiceV2
    {
        private readonly HttpClient _http;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger _logger;

        public APIHandlingServiceV2(HttpClient _http, IHttpClientFactory _httpClientFactory, ILoggerFactory loggerFactory)
        {
            this._httpClientFactory = _httpClientFactory;
            this._http = _http;
            _logger = loggerFactory.CreateLogger("APIHandlingServiceV2");
        }

        // [TODO]: Add logger
        public async Task<string> GetJsonAsync(string EndPoint, object Data)
        {
            var GUID = Guid.NewGuid().ToString();

            _logger.LogInformation("[GUID: " + GUID + "] API Getting from [URL: " + EndPoint + "]");

            try
            {
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(EndPoint),
                    Content = new StringContent(JsonConvert.SerializeObject(Data), System.Text.Encoding.UTF8, "application/json")
                };

                HttpResponseMessage Response = await _http.SendAsync(request);
                _logger.LogInformation("[GUID: " + GUID + "] HTTPResponseMessage: " + Response.StatusCode.ToString() + "]");

                switch (Response.StatusCode)
                {
                    case System.Net.HttpStatusCode.OK:
                        return await Response.Content.ReadAsStringAsync();
                    case System.Net.HttpStatusCode.NotFound:
                        return "API_URL_NOT_FOUND";
                    default:
                        return "ERROR";
                }
            }
            catch (Exception ex)
            {
                return "Error";
            }
        }

        public async Task<string> GetJsonAsync(string EndPoint)
        {
            var GUID = Guid.NewGuid().ToString();

            _logger.LogInformation("[GUID: " + GUID + "] API Getting from [URL: " + EndPoint + "]");

            try
            {
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(EndPoint)                
                };

                HttpResponseMessage Response = await _http.SendAsync(request);
                _logger.LogInformation("[GUID: " + GUID + "] HTTPResponseMessage: " + Response.StatusCode.ToString() + "]");

                switch (Response.StatusCode)
                {
                    case System.Net.HttpStatusCode.OK:
                        return await Response.Content.ReadAsStringAsync();
                    case System.Net.HttpStatusCode.NotFound:
                        return "API_URL_NOT_FOUND";
                    default:
                        return "ERROR";
                }
            }
            catch (Exception ex)
            {
                return "Error";
            }
        }

        public async Task<T?> GetJsonAsync<T>(string EndPoint, object Data)
        {
            var GUID = Guid.NewGuid().ToString();

            _logger.LogInformation("[GUID: " + GUID + "] API Getting from [URL: " + EndPoint + "]");

            try
            {
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(EndPoint),
                    Content = new StringContent(JsonConvert.SerializeObject(Data), System.Text.Encoding.UTF8, "application/json")
                };

                HttpResponseMessage Response = await _http.SendAsync(request);
                _logger.LogInformation("[GUID: " + GUID + "] HTTPResponseMessage: " + Response.StatusCode.ToString() + "]");

                if (Response.IsSuccessStatusCode)
                {
                    var response = await Response.Content.ReadAsStringAsync();
                    var DeserializeObject = JsonConvert.DeserializeObject<T>(response);

                    if (DeserializeObject != null)
                    {
                        _logger.LogInformation("[GUID: " + GUID + "] API Getting from [URL: " + EndPoint + "] and [Responded: " + response + " ]");
                        return DeserializeObject;
                    }
                    else
                    {
                        return default;
                    }
                }
                else
                {
                    return default;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public async Task<string> PostAsync(string EndPoint, object Data)
        {
            var GUID = Guid.NewGuid().ToString();

            try
            {
                var requestParam = JsonConvert.SerializeObject(Data);
                var JsonContent = new StringContent(requestParam, Encoding.UTF8, "application/json");
                string jsonString = await JsonContent.ReadAsStringAsync();

                _logger.LogInformation("[GUID: " + GUID + "] API Posting to [URL: " + EndPoint + "] with [Request Params: " + requestParam + "]");

                HttpResponseMessage Response = await _http.PostAsync(EndPoint, JsonContent);
                _logger.LogInformation("[GUID: " + GUID + "] HTTPResponseMessage: " + Response.StatusCode.ToString() + "]");

                if (Response.IsSuccessStatusCode)
                {
                    string Content = await Response.Content.ReadAsStringAsync();
                    _logger.LogInformation("[GUID: " + GUID + "] API Posting to [URL: " + EndPoint + "] with [Request Params: " + requestParam + "] and [Responded: " + Content + " ]");
                    
                    return Content;
                }
                else
                {
                    _logger.LogInformation("API Posting to [URL: " + EndPoint + "] with [Request Params: " + requestParam + "] hit Error - " + Response.StatusCode + " ]");

                    return "ERROR";
                }
            }
            catch (Exception ex)
            {
                //SetTempDataMessage(ActionMessage.Fail, AlertType.Danger, ex.Message);
                _logger.LogInformation("API Posting to [URL: " + EndPoint + "] with [Request Params: " + JsonConvert.SerializeObject(Data) + "] hit Exception - " + ex + " ]");
                return "ERROR";
            }
        }
    }
}
