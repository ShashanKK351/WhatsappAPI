using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsAppNotificationAPI.Common.DTOs.Requests
{
    public class GetTokenDTO
    {
        /// <summary>
        /// The AppName/UserName
        /// </summary>
        public required string UserName { get; set; }

        /// <summary>
        /// The Credentials for the respective user
        /// </summary>
        public required string Credentials { get; set; }
    }
}
