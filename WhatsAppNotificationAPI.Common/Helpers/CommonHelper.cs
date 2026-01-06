using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.Enums;

namespace WhatsAppNotificationAPI.Common.Helpers
{
    public static class CommonHelper
    {
        public static string GetTemplateInfoValue(string TemplateId, List<string> Variables) =>
            $"{TemplateId}~{string.Join("~", Variables)}";

        public static string GetTypeValue(MediaTypes MediaType, string MediaFileName) =>
            MediaType == MediaTypes.Document
                ? $"{MediaType.ToString().ToLower()}{MediaFileName}"
                : MediaType.ToString().ToLower();

        public static string GetButtonVariablesString(List<string> ButtonVariables) => string.Join("~", ButtonVariables);
    }
}
