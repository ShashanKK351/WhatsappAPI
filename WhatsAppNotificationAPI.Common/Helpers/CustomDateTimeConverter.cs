using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using WhatsAppNotificationAPI.Common.Constants;

namespace WhatsAppNotificationAPI.Common.Helpers
{
    public class CustomDateTimeConverter : JsonConverter<DateTime>
    {
        public override DateTime Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var dateString = reader.GetString();
            return DateTime.ParseExact(
                dateString!,
                AppConstants.VendorApiResDateTimeFormat,
                CultureInfo.InvariantCulture
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            DateTime value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(
                value.ToString(
                    AppConstants.VendorApiResDateTimeFormat,
                    CultureInfo.InvariantCulture
                )
            );
        }
    }
}
