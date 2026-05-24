using SMSv1.Constant;

namespace SMSv1.Models.Common
{
    public class DeserializeWrapper<T>
    {
        public T Data { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseMsg { get; set; }
        public bool IsSuccess => false;
    }
}
