using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsAppNotificationAPI.Infrastructure.Models
{
    internal class WaLog : BaseRecord
    {
        /// <summary>
        /// The Message Guid which is being returned by vendor API to identify the whatsapp message
        /// </summary>
        [Key]
        [StringLength(50)]
        public required string MessageGuid { get; set; }

        /// <summary>
        /// The Application Id for the Current User
        /// </summary>
        [Required]
        public required Guid AppId { get; set; }

        /// <summary>
        /// The Application Name for the Current User
        /// </summary>
        [Required]
        [StringLength(200)]
        public required string AppName { get; set; }
    }
}
