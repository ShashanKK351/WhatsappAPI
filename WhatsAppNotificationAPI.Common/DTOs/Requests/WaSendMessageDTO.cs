using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.Enums;
using static WhatsAppNotificationAPI.Common.Constants.AppConstants;

namespace WhatsAppNotificationAPI.Common.DTOs.Requests
{
    public class WaSendMessageDTO
    {
        /// <summary>
        /// Template Id of the message
        /// </summary>
        [Required(ErrorMessage = "TemplateId is required.")]
        [MaxLength(100)]
        public required string TemplateId { get; set; }

        /// <summary>
        /// List of Recipients/Mobile Numbers to send message to
        /// </summary>
        [Required(ErrorMessage = "List of Recipients is required.")]
        public required List<string> Recipients { get; set; }

        /// <summary>
        /// Message Type
        /// </summary>
        [Required(ErrorMessage = "Message Type is required.")]
        [EnumDataType(
            typeof(MessageTypes),
            ErrorMessage = "Invalid Message Type .Allowed values are : \n1 for Plain Text \n 3 for Text with Media"
        )]
        public required MessageTypes MessageType { get; set; }

        /// <summary>
        /// Unique Id to idnetify each message against its Id in case of multiple Acknowledgements
        /// </summary>
        public required long Id { get; set; }

        /// <summary>
        /// List of Message Variables if any
        /// </summary>
        public List<string> MessageVariables { get; set; } = new List<string>();

        /// <summary>
        /// Dynamic Link part in case a Link is associated with button click of the template
        /// </summary>
        public string? DynamicLinkPart { get; set; }

        /// <summary>
        /// List of Button Variables that will be required on button click e.g. Pay Now
        /// </summary>
        public List<string> ButtonVariables { get; set; } = new List<string>();

        /// <summary>
        /// Media File Link in case of Text with Media
        /// </summary>
        public string? MediaFileLink { get; set; }

        /// <summary>
        /// Media File Name in case Media File is Document/PDF
        /// </summary>
        public string? MediaFileName { get; set; }

        /// <summary>
        /// Media Type in case of Text with Media
        /// </summary>
        [EnumDataType(
            typeof(MediaTypes),
            ErrorMessage = "Invalid Media Type .Allowed values are : \n1 for Image \n 2 for Video \n 3 for Document"
        )]
        public MediaTypes? MediaType { get; set; }

        /// <summary>
        /// Content Type in case of Text with Media
        /// </summary>
        public string? ContentType { get; set; }
    }
}
