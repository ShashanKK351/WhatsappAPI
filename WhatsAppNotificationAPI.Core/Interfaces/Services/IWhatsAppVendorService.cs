using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.DTOs.Requests;
using WhatsAppNotificationAPI.Common.DTOs.Responses;
using WhatsAppNotificationAPI.Common.Enums;

namespace WhatsAppNotificationAPI.Core.Interfaces.Services
{
    public interface IWhatsAppVendorService
    {
        /// <summary>
        /// Get vendor token
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<string> GetVendorTokenAsync(
            ApplicationTypes applicationType,
            CancellationToken cancellationToken
        );

        /// <summary>
        /// Sends Plain/Media WhatsApp Message
        /// </summary>
        /// <param name="waSendMessageDTO">Custom DTO with message details</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<VendorMessageResponse> SendMessageAsync(
            List<WaSendMessageDTO> waSendMessageDTOList,
            ApplicationTypes applicationType,
            CancellationToken cancellationToken
        );
    }
}
