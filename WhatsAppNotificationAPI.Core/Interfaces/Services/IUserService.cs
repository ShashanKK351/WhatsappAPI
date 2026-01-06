using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.DTOs.Requests;
using WhatsAppNotificationAPI.Common.DTOs.Responses;

namespace WhatsAppNotificationAPI.Core.Interfaces.Services
{
    public interface IUserService
    {
        Task<UserDetailsDTO?> AuthenticateUserAsync(
            GetTokenDTO User,
            CancellationToken cancellationToken
        );

        Task<bool> RegisterUserAsync(
            UserRegistrationDTO userRegistrationDTO,
            CancellationToken cancellationToken
        );
    }
}
