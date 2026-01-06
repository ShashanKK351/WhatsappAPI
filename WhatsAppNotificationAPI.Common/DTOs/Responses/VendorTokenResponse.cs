using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.Constants;
using WhatsAppNotificationAPI.Common.Helpers;

namespace WhatsAppNotificationAPI.Common.DTOs.Responses
{
    public class VendorTokenResponse
    {
        [JsonPropertyName("token")]
        public required string Token { get; set; }

        [JsonPropertyName("expiryDate")]
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public required DateTime ExpiryDate { get; set; }
    }
}
