using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.Enums;

namespace WhatsAppNotificationAPI.Common.Constants
{
    public class AppConstants
    {
        //JWT Constants
        public const string Bearer = nameof(Bearer);
        public const string Basic = nameof(Basic);
        public const string ApplicationType = nameof(ApplicationType);
        public const string JWT_ISSUER_CONFIG_KEY = "Jwt:Issuer";
        public const string JWT_AUDIENCE_CONFIG_KEY = "Jwt:Audience";
        public const string JWT_SECRET_KEY_CONFIG_KEY = "Jwt:Key";
        public const string JWT_EXPIRES_AT_CONFIG_KEY = "Jwt:ExpiresAt";
        public const int VENDOR_TOKEN_BUFFER_TIME_IN_MINS = -5;

        public const string SCHEMA_NAME = nameof(SCHEMA_NAME);

        //vendor api constants
        public static string VENDOR_API_BASIC_TOKEN_KEY(ApplicationTypes application) =>
            $"VendorApiSettings:BasicAuthToken:{application}";

        public const string VENDOR_API_BASE_URL_KEY = "VendorApiSettings:BaseUrl";
        public const string VENDOR_API_TOKEN_URL_KEY = "VendorApiSettings:TokenEndpoint";
        public const string VENDOR_API_SEND_MESSAGE_URL_KEY =
            "VendorApiSettings:SendMessageEndpoint";
        public const string VENDOR_API_META_DATA = "VendorApiSettings:Metadata";
        public const string VendorApiResDateTimeFormat = "yyyy-MM-dd HH:mm:ss";
        public const string WaMessageClient = nameof(WaMessageClient);
    }
}
