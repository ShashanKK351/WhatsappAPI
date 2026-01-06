using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WhatsAppNotificationAPI.Common.Helpers
{
    /// <summary>
    /// Converter that handles both single objects and arrays deserialization
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class SingleOrArrayConverter<T> : JsonConverter<List<T>>
    {
        public override List<T>? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.StartArray:
                    return JsonSerializer.Deserialize<List<T>>(ref reader, options);

                //if its a single object Deserialize and wrap it in a List
                case JsonTokenType.StartObject:
                    var singleItem = JsonSerializer.Deserialize<T>(ref reader, options);
                    return singleItem != null ? new List<T> { singleItem } : null;

                case JsonTokenType.Null:
                    return null;

                default:
                    throw new JsonException();
            }
        }

        public override void Write(
            Utf8JsonWriter writer,
            List<T> value,
            JsonSerializerOptions options
        )
        {
            JsonSerializer.Serialize(writer, value, options);
        }
    }
}
