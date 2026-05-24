using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace SMSv1.Services
{
    public class TempDataAccessor : ITempDataAccessor
    {
        private readonly ITempDataDictionary _tempData;

        public TempDataAccessor(ITempDataDictionaryFactory tempDataDictionaryFactory)
        {
            _tempData = tempDataDictionaryFactory.GetTempData(new DefaultHttpContext());
        }

        public object this[string key]
        {
            get => _tempData[key];
            set => _tempData[key] = value;
        }
    }
}
