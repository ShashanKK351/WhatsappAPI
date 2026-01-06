using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.DTOs.Common;
using WhatsAppNotificationAPI.Common.DTOs.Responses;
using WhatsAppNotificationAPI.Core.Interfaces.Repositories;
using WhatsAppNotificationAPI.Infrastructure.Data;
using WhatsAppNotificationAPI.Infrastructure.Models;

namespace WhatsAppNotificationAPI.Infrastructure.Repositories
{
    public class WhatsAppMessageRepository : IWhatsAppMessageRepository
    {
        private readonly WhatsAppAPIDbContext _context;

        public WhatsAppMessageRepository(WhatsAppAPIDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Converts a Log entity to Log model
        /// </summary>
        /// <param name="waLogDTO"></param>
        /// <returns></returns>
        private WaLog EntityToModel(WaLogDTO waLogDTO) =>
            new WaLog()
            {
                MessageGuid = waLogDTO.MessageGuid,
                AppId = waLogDTO.ApplicationId,
                AppName = waLogDTO.ApplicationName,
            };

        public async Task<bool> SaveMessageLogsAsync(
            WaLogDTO waLogDTO,
            CancellationToken cancellationToken
        )
        {
            await _context.WaLogs.AddAsync(EntityToModel(waLogDTO), cancellationToken);
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
