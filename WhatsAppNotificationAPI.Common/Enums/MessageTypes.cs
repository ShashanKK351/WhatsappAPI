using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsAppNotificationAPI.Common.Enums
{
    /// <summary>
    /// Type of messages allowed in external Vendor API
    /// </summary>
    public enum MessageTypes
    {
        [Display(Name = "Plain Text")]
        PlainText = 1,

        [Display(Name = "Text With Media")]
        TextWithMedia = 3,
    }
}
