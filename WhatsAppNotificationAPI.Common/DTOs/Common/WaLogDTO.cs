using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsAppNotificationAPI.Common.DTOs.Common
{
    public class WaLogDTO
    {
        public required string MessageGuid { get; set; }
        public required Guid ApplicationId { get; set; }
        public required string ApplicationName { get; set; }
    }
}
