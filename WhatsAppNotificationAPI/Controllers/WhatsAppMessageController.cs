using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WhatsAppNotificationAPI.Common.DTOs.Requests;
using WhatsAppNotificationAPI.Common.DTOs.Responses;
using WhatsAppNotificationAPI.Core.Interfaces.Services;

namespace WhatsAppNotificationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WhatsAppMessageController : ControllerBase
    {
        private readonly IWhatsAppMessageService _whatsAppMessageService;

        /// <summary>
        /// Initializes a new instance of the <see cref="WhatsAppMessageController"/> class.
        /// </summary>
        /// <param name="whatsAppMessageService"></param>
        public WhatsAppMessageController(IWhatsAppMessageService whatsAppMessageService)
        {
            _whatsAppMessageService = whatsAppMessageService;
        }

        /// <summary>
        /// Sends a WhatsApp message to specified Recipients with/without media
        /// </summary>
        /// <param name="waSendMessageDTO"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost("SendMessage")]
        public async Task<ActionResult<ResponseBaseDTO<VendorMessageResponse>>> SendMessage(
            [FromBody] List<WaSendMessageDTO> waSendMessageDTO,
            CancellationToken cancellationToken
        )
        {
            var res = await _whatsAppMessageService.SendMessageAsync(
                waSendMessageDTO,
                cancellationToken
            );

            return res.IsSuccess
                ? Ok(
                    ResponseBaseDTO<VendorMessageResponse>.Success(
                        res,
                        "Successfully Send Message to specified Recipients"
                    )
                )
                : BadRequest(
                    ResponseBaseDTO<VendorMessageResponse>.Failure("Failed to Send Message", res)
                );
        }
    }
}
