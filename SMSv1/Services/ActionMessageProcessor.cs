using SMSv1.Constant;
using SMSv1.Models;

namespace SMSv1.Services
{
    public class ActionMessageProcessor
    {
        public static ActionMessageHandler SetActionMessageProcessor(APIResponse response)
        {
            //var ModelResponse = GetModelResponse(response);

            if (response != null)
            {
                switch (response.ResponseCode)
                {
                    case APIResponseCode.SUCCESS:
                        return SetTempDataMessage(ActionMessage.Success, AlertType.Success, response.ResponseMsg);
                    case APIResponseCode.FAILURE:
                        return SetTempDataMessage(ActionMessage.Fail, AlertType.Danger, "Kindly Contact Admin.");
                    default:
                        return SetTempDataMessage(ActionMessage.Warning, AlertType.Warning, !string.IsNullOrEmpty(response.ResponseMsg) ? response.ResponseMsg : "Warning!" );
                }
            }
            else
            {
                return SetTempDataMessage(ActionMessage.Fail, AlertType.Danger, "Kindly Contact Admin.");
            }
        }

        public static ActionMessageHandler ResetActionMessageProcessor(ActionMessageHandler actionMessageHandler)
        {
            if (actionMessageHandler != null && actionMessageHandler.ActionMessageID != ActionMessage.None)
            {
                return new ActionMessageHandler()
                {
                    ActionMessageID = ActionMessage.None,
                    AlertType = actionMessageHandler.AlertType,
                    Message = actionMessageHandler.Message
                };
            }
            else
            {
                return new ActionMessageHandler()
                {
                    ActionMessageID = ActionMessage.None,
                    AlertType = null,
                    Message = null
                };
            }
        }

        private static ActionMessageHandler SetTempDataMessage(ActionMessage actionMessageID, string alertType, string message)
        {
            return new ActionMessageHandler()
            {
                ActionMessageID = actionMessageID,
                AlertType = alertType,
                Message = message
            };
        }
    }
}
