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
    /// Helper class for JSON serialization and deserialization
    /// </summary>
    public static class SerializationHelper
    {
        /// <summary>
        /// Centralized JSON serialization options for the entire application
        /// </summary>
        private static readonly JsonSerializerOptions DefaultOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = false, // Set to true for debugging if needed
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
        };

        /// <summary>
        /// serializes an object to JSON string
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static string Serialize<T>(this T obj, JsonSerializerOptions? options = null) =>
            JsonSerializer.Serialize(obj, options ?? DefaultOptions);

        /// <summary>
        /// Deserializes a JSON string to an object
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="json"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static T? Deserialize<T>(this string json, JsonSerializerOptions? options = null) =>
            JsonSerializer.Deserialize<T>(json, options ?? DefaultOptions);
    }
}
