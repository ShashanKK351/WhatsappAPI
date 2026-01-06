using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.DTOs.Requests;
using WhatsAppNotificationAPI.Common.DTOs.Responses;
using WhatsAppNotificationAPI.Core.Interfaces.Repositories;
using WhatsAppNotificationAPI.Core.Interfaces.Services;
using BCryptNet = BCrypt.Net.BCrypt;

namespace WhatsAppNotificationAPI.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDetailsDTO?> AuthenticateUserAsync(
            GetTokenDTO User,
            CancellationToken cancellationToken
        )
        {
            var userDetails = await _userRepository.FindUserAsync(User.UserName, cancellationToken);

            if (userDetails != null)
                userDetails.IsAuthenticated = BCryptNet.Verify(
                    User.Credentials,
                    userDetails.HashedCredentials
                );

            return userDetails;
        }

        public async Task<bool> RegisterUserAsync(
            UserRegistrationDTO userRegistrationDTO,
            CancellationToken cancellationToken
        )
        {
            //Hash the password before saving the entity to DB
            userRegistrationDTO.Credentials = BCryptNet.HashPassword(
                userRegistrationDTO.Credentials
            );

            return await _userRepository.RegisterUserAsync(userRegistrationDTO, cancellationToken);
        }
    }
}
