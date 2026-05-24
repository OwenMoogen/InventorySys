using System.Collections.Concurrent;
using SMSv1.Models;

namespace SMSv1.InMemory
{
    public static class SystemLookupInMemoryService
    {
        private static ConcurrentDictionary<int, List<SystemLookUp>> _systemLookUpCache = new ConcurrentDictionary<int, List<SystemLookUp>>();

        // initialize when application runs


        #region Internal Usage
        // GetByDefGroup with what status = A / H or ALL

        #endregion
    }
}
