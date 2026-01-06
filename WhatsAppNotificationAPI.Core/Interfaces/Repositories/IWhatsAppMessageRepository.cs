using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.DTOs.Common;
using WhatsAppNotificationAPI.Common.DTOs.Responses;

namespace WhatsAppNotificationAPI.Core.Interfaces.Repositories
{
    public interface IWhatsAppMessageRepository
    {
        Task<bool> SaveMessageLogsAsync(WaLogDTO waLogDTO, CancellationToken cancellationToken);
    }
}
