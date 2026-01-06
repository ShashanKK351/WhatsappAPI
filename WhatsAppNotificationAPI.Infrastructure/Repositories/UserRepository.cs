using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WhatsAppNotificationAPI.Common.DTOs.Requests;
using WhatsAppNotificationAPI.Common.DTOs.Responses;
using WhatsAppNotificationAPI.Core.Interfaces.Repositories;
using WhatsAppNotificationAPI.Infrastructure.Data;
using WhatsAppNotificationAPI.Infrastructure.Models;

namespace WhatsAppNotificationAPI.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly WhatsAppAPIDbContext _context;

        public UserRepository(WhatsAppAPIDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Converts a user entity to user model
        /// </summary>
        /// <param name="User"></param>
        /// <returns></returns>
        private WaUser EntityToUserModel(UserRegistrationDTO User) =>
            new WaUser()
            {
                AppName = User.AppName,
                Credentials = User.Credentials,
                ApplicationType = User.ApplicationType,
            };

        public async Task<UserDetailsDTO?> FindUserAsync(
            string UserName,
            CancellationToken cancellationToken
        )
        {
            var userDetails = await _context
                .WaUsers.Where(x => x.AppName == UserName)
                .Select(x => new
                {
                    x.AppId,
                    x.Credentials,
                    x.ApplicationType,
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (userDetails == null)
                return null;

            return new UserDetailsDTO
            {
                UserAppId = userDetails.AppId,
                HashedCredentials = userDetails.Credentials,
                ApplicationType = userDetails.ApplicationType,
            };
        }

        public async Task<bool> RegisterUserAsync(
            UserRegistrationDTO userRegistrationDTO,
            CancellationToken cancellationToken
        )
        {
            await _context.WaUsers.AddAsync(
                EntityToUserModel(userRegistrationDTO),
                cancellationToken
            );

            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
