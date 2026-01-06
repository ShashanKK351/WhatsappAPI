using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppNotificationAPI.Common.Enums;

namespace WhatsAppNotificationAPI.Infrastructure.Models
{
    internal class WaUser : BaseRecord
    {
        /// <summary>
        /// The Application Id for the Current User
        /// </summary>
        [Key]
        [StringLength(50)]
        public Guid AppId { get; set; } = Guid.NewGuid();

        /// <summary>
        /// The Application Name for the Current User
        /// </summary>
        [Required]
        [StringLength(200)]
        public required string AppName { get; set; }

        /// <summary>
        /// The Application Type for the Current User
        /// </summary>
        [Required]
        public required ApplicationTypes ApplicationType { get; set; }

        /// <summary>
        /// The Credentials for the Current User
        /// </summary>
        [Required]
        [StringLength(2000)]
        public required string Credentials { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;
    }
}
