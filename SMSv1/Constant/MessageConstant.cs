using System;

namespace SMSv1.Constant
{
    public static class AlertMessage
    {
        public const string AddedSuccessful = "Added Successfully";
        public const string AddFail = "Add Failed";
        public const string UpdatedSuccessful = "Updated Successfully";
        public const string UpdateFail = "Update Failed";
        public const string DeletedSuccessful = "Deleted Successfully";
        public const string DeleteFail = "Deletion Failed";
        public const string LoadFail = "Data fail to be loaded";
        public const string ServerRespondingNULL = "The server is responding with null.";
    }

    public static class AlertType
    {
        public const string Primary = "alert-primary";
        public const string Secondary = "alert-secondary";
        public const string Success = "alert-success";
        public const string Danger = "alert-danger";
        public const string Warning = "alert-warning";
        public const string Info = "alert-info";
        public const string Light = "alert-light";
        public const string Dark = "alert-dark";
    }

    public enum ActionMessage
    {
        None = 0,
        Success = 1,
        Fail = 2,
        Warning = 3
    }
}
