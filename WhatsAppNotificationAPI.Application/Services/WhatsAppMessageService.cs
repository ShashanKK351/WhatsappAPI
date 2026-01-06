using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using WhatsAppNotificationAPI.Common.Constants;
using WhatsAppNotificationAPI.Common.DTOs.Common;
using WhatsAppNotificationAPI.Common.DTOs.Requests;
using WhatsAppNotificationAPI.Common.DTOs.Responses;
using WhatsAppNotificationAPI.Common.Enums;
using WhatsAppNotificationAPI.Core.Interfaces.Repositories;
using WhatsAppNotificationAPI.Core.Interfaces.Services;

namespace WhatsAppNotificationAPI.Application.Services
{
    public class WhatsAppMessageService : IWhatsAppMessageService
    {
        private readonly IWhatsAppVendorService _whatsAppVendorService;
        private readonly IWhatsAppMessageRepository _whatsAppMessageRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<WhatsAppMessageService> _logger;

        public WhatsAppMessageService(
            IWhatsAppVendorService whatsAppVendorService,
            IWhatsAppMessageRepository whatsAppMessageRepository,
            IHttpContextAccessor httpContextAccessor,
            ILogger<WhatsAppMessageService> logger
        )
        {
            _whatsAppVendorService = whatsAppVendorService;
            _whatsAppMessageRepository = whatsAppMessageRepository;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        private (Guid AppId, string UserName, ApplicationTypes applicationType) GetUserContext()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            string appIdString = user!.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            string username = user.FindFirst(ClaimTypes.Name)?.Value!;
            string appTypeString = user.FindFirst(AppConstants.ApplicationType)?.Value!;

            if (!Guid.TryParse(appIdString, out Guid appId))
                throw new Exception("Invalid AppId claim in token.");
            if (
                !Enum.TryParse<ApplicationTypes>(
                    appTypeString,
                    out ApplicationTypes applicationType
                )
            )
                throw new Exception($"Invalid ApplicationType claim in token: {appTypeString}");

            return (appId, username, applicationType);
        }

        public async Task<VendorMessageResponse> SendMessageAsync(
            List<WaSendMessageDTO> waSendMessageDTOList,
            CancellationToken cancellationToken
        )
        {
            var (appId, userName, applicationType) = GetUserContext();

            var externalServiceResponse = await _whatsAppVendorService.SendMessageAsync(
                waSendMessageDTOList,
                applicationType,
                cancellationToken
            );

            if (externalServiceResponse.IsSuccess)
            {
                var successfulLogsCount = 0;
                var failedLogsCount = 0;

                foreach (var messageId in externalServiceResponse.MessageIds)
                {
                    var logEntity = new WaLogDTO()
                    {
                        ApplicationId = appId,
                        ApplicationName = userName,
                        MessageGuid = messageId,
                    };

                    var isLogInserted = await _whatsAppMessageRepository.SaveMessageLogsAsync(
                        logEntity,
                        cancellationToken
                    );

                    if (isLogInserted)
                    {
                        successfulLogsCount++;
                    }
                    else
                    {
                        failedLogsCount++;
                        _logger.LogWarning(
                            "Failed to save message log for GUID: {MessageGuid}, AppId: {AppId}",
                            messageId,
                            appId
                        );
                    }
                }

                _logger.LogInformation(
                    "Message logging completed. Success: {SuccessCount}, Failed: {FailedCount}",
                    successfulLogsCount,
                    failedLogsCount
                );
            }

            return externalServiceResponse;
        }
    }
}
