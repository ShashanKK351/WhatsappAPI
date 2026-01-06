using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsAppNotificationAPI.Infrastructure.Models
{
    /// <summary>
    /// The Base Record for all Models
    /// </summary>
    internal class BaseRecord
    {
        /// <summary>
        /// Entry Date of the record
        /// </summary>
        public DateTime EntryDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// The Machine User
        /// </summary>
        [StringLength(50)]
        public string? MachineUser { get; set; }

        /// <summary>
        /// The Name of the machine
        /// </summary>
        [StringLength(50)]
        public string? MachineName { get; set; }

        /// <summary>
        /// The IP Address of the machine
        /// </summary>
        [StringLength(50)]
        public string? MachineIp { get; set; }
    }
}
