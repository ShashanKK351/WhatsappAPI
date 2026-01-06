using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.Enums;

namespace WhatsAppNotificationAPI.Common.DTOs.Requests
{
    public class UserRegistrationDTO
    {
        /// <summary>
        /// The name of the App
        /// </summary>
        [Required(ErrorMessage = "AppName is required.")]
        [MaxLength(200, ErrorMessage = "AppName cannot exceed 200 characters.")]
        public required string AppName { get; set; }

        /// <summary>
        /// The credentials for the App
        /// </summary>
        [Required(ErrorMessage = "Password is required.")]
        [MaxLength(100, ErrorMessage = "Password cannot exceed 100 characters.")]
        [RegularExpression(
            @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*#?&]).{8,}$",
            ErrorMessage = "Password must contain:\n• At least 8 characters\n• One uppercase letter\n• One lowercase letter\n• One number\n• One special character (@$!%*#?&)"
        )]
        public required string Credentials { get; set; }

        /// <summary>
        /// Application Type by default Others unless passed Specifically
        /// </summary>
        [EnumDataType(
            typeof(ApplicationTypes),
            ErrorMessage = "Invalid Application Type .Allowed values are : \n1 for Payment \n 2 for Others"
        )]
        public ApplicationTypes ApplicationType { get; set; } = ApplicationTypes.Others;
    }
}
