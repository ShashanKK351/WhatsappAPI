using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.Enums;

namespace WhatsAppNotificationAPI.Common.DTOs.Responses
{
    public class UserDetailsDTO
    {
        public bool IsAuthenticated { get; set; } = false;
        public Guid UserAppId { get; set; } = Guid.Empty;
        public ApplicationTypes ApplicationType { get; set; } = ApplicationTypes.Others;
        public string HashedCredentials { get; set; } = string.Empty;
    }
}
