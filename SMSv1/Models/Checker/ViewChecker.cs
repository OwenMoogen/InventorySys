#nullable disable warnings 
using SMSv1.Models.Common;

namespace SMSv1.Models.Checker
{
    public class ViewChecker: APIResponseV2
    {
        public ViewCheckerDataMap datamap { get; set; }

    }

    public class ViewCheckerDataMap
    {
        public List<MissMatchItems> mismatchItems { get; set; }
        public CheckerMaster stockCheckMaster { get; set; }
    }

    public class MissMatchItems
    {
        public string modelCode { get; set; }
        public string reasonFlagged { get; set; }
    }


}
