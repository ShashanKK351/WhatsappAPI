using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.DTOs.Requests;
using WhatsAppNotificationAPI.Common.DTOs.Responses;

namespace WhatsAppNotificationAPI.Core.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<UserDetailsDTO?> FindUserAsync(string UserName, CancellationToken cancellationToken);

        Task<bool> RegisterUserAsync(
            UserRegistrationDTO userRegistrationDTO,
            CancellationToken cancellationToken
        );
    }
}
