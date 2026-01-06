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
    public class VendorMessageResponse
    {
        [JsonPropertyName("MESSAGEACK")]
        public MessageAck? MessageAck { get; set; }

        // These properties are for internal use/error handling
        [JsonIgnore]
        public bool IsSuccess => MessageAck?.Guid != null && MessageAck.Guid.Any();

        [JsonIgnore]
        public List<string> MessageIds =>
            MessageAck?.Guid?.Select(g => g.GuidValue).ToList() ?? new List<string>();

        [JsonIgnore]
        public string Status { get; set; } = string.Empty;

        [JsonIgnore]
        public string ErrorMessage { get; set; } = string.Empty;
    }

    public class MessageAck
    {
        [JsonPropertyName("GUID")]
        [JsonConverter(typeof(SingleOrArrayConverter<GuidDetails>))]
        public List<GuidDetails>? Guid { get; set; }
    }

    public class GuidDetails
    {
        [JsonPropertyName("SUBMITDATE")]
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime SubmitDate { get; set; }

        [JsonPropertyName("GUID")]
        public string GuidValue { get; set; } = string.Empty;

        [JsonPropertyName("ID")]
        public int Id { get; set; }
    }
}
