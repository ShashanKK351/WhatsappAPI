using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.Constants;
using WhatsAppNotificationAPI.Common.Enums;

namespace WhatsAppNotificationAPI.Common.DTOs.Common
{
    public class VendorAPIConfig
    {
        /// <summary>
        /// Root vendor request model
        /// Uses JsonPropertyName to handle vendor's @ prefix requirement
        /// </summary>
        public class VendorSendMessageRequest
        {
            [JsonPropertyName("@VER")]
            public required string Version { get; set; }

            [JsonPropertyName("USER")]
            public required VendorUser User { get; set; }

            [JsonPropertyName("SMS")]
            public required List<VendorSms> Sms { get; set; }
        }

        public class VendorUser
        {
            [JsonPropertyName("@CH_TYPE")]
            public required string ChannelType { get; set; }

            [JsonPropertyName("@UNIXTIMESTAMP")]
            public string UnixTimestamp { get; set; } = "";
        }

        public class VendorSms
        {
            [JsonPropertyName("@UDH")]
            public required string Udh { get; set; }

            [JsonPropertyName("@CODING")]
            public required string Coding { get; set; }

            [JsonPropertyName("@TEMPLATEINFO")]
            public required string TemplateInfo { get; set; }

            [JsonPropertyName("@MEDIADATA")]
            public string? MediaFileLink { get; set; }

            [JsonPropertyName("@TYPE")]
            public string? Type { get; set; }

            [JsonPropertyName("@PROPERTY")]
            public required string Property { get; set; }

            [JsonPropertyName("@MSGTYPE")]
            public required string MessageType { get; set; }

            [JsonPropertyName("@B_URLINFO")]
            public string? DynamicLinkPart { get; set; }

            [JsonPropertyName("@BTN_PAYLOAD0")]
            public string? ButtonVariables { get; set; }

            [JsonPropertyName("@ID")]
            public required string Id { get; set; }

            [JsonPropertyName("@CONTENTTYPE")]
            public string? ContentType { get; set; }

            [JsonPropertyName("ADDRESS")]
            public List<VendorAddress> Address { get; set; } = new List<VendorAddress>();
        }

        public class VendorAddress
        {
            [JsonPropertyName("@FROM")]
            public required string From { get; set; }

            [JsonPropertyName("@TO")]
            public required string To { get; set; }

            [JsonPropertyName("@SEQ")]
            public required string Seq { get; set; }

            [JsonPropertyName("@TAG")]
            public required string Tag { get; set; }
        }

        /// <summary>
        /// Configuration model for metadata from appsettings.json
        /// </summary>
        public class VendorApiMetadata
        {
            public required string Version { get; set; }
            public required string ChannelType { get; set; }
            public required string FromNumber { get; set; }
            public required string Udh { get; set; }
            public required string Coding { get; set; }
            public required string Property { get; set; }
            public required string Id { get; set; }
        }
    }
}
