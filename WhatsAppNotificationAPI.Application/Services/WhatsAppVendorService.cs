using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WhatsAppNotificationAPI.Common.Constants;
using WhatsAppNotificationAPI.Common.DTOs.Requests;
using WhatsAppNotificationAPI.Common.DTOs.Responses;
using WhatsAppNotificationAPI.Common.Enums;
using WhatsAppNotificationAPI.Common.Helpers;
using WhatsAppNotificationAPI.Core.Interfaces.Services;
using static WhatsAppNotificationAPI.Common.DTOs.Common.VendorAPIConfig;

namespace WhatsAppNotificationAPI.Application.Services
{
    public class WhatsAppVendorService : IWhatsAppVendorService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ConcurrentDictionary<ApplicationTypes, string> _cachedTokens = new();
        private readonly ConcurrentDictionary<ApplicationTypes, DateTime> _tokenExpiries = new();
        private readonly ConcurrentDictionary<ApplicationTypes, SemaphoreSlim> _tokenLocks = new();
        private ILogger<WhatsAppVendorService> _logger;
        private readonly IConfiguration _configuration;

        public WhatsAppVendorService(
            IHttpClientFactory httpClientFactory,
            ILogger<WhatsAppVendorService> logger,
            IConfiguration configuration
        )
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _configuration = configuration;
        }

        /// <summary>
        /// Builds the complex vendor JSON request body
        /// All static metadata comes from appsettings.json
        /// </summary>
        private string BuildSendMessageRequestBody(List<WaSendMessageDTO> waSendMessageDTOList)
        {
            var metaData = _configuration
                .GetSection(AppConstants.VENDOR_API_META_DATA)
                .Get<VendorApiMetadata>();

            var smsList = new List<VendorSms>();

            //foreach (var waSendMessageDTO in waSendMessageDTOList)
            for (int i = 0; i < waSendMessageDTOList.Count; i++)
            {
                var addresses = waSendMessageDTOList[i]
                    .Recipients.Select(
                        (phone, index) =>
                            new VendorAddress
                            {
                                From = metaData!.FromNumber,
                                To = phone,
                                Seq = (index + 1).ToString(),
                                Tag = Guid.NewGuid().ToString(),
                            }
                    )
                    .ToList();

                var sms = new VendorSms
                {
                    Udh = metaData!.Udh,
                    Coding = metaData.Coding,
                    TemplateInfo =
                        waSendMessageDTOList[i].MessageVariables != null
                        && waSendMessageDTOList[i].MessageVariables.Any()
                            ? CommonHelper.GetTemplateInfoValue(
                                waSendMessageDTOList[i].TemplateId,
                                waSendMessageDTOList[i].MessageVariables
                            )
                            : waSendMessageDTOList[i].TemplateId,
                    Property = metaData.Property,
                    Type =
                        (
                            waSendMessageDTOList[i].MessageType == MessageTypes.TextWithMedia
                            && waSendMessageDTOList[i].MediaFileLink != null
                        )
                            ? CommonHelper.GetTypeValue(
                                waSendMessageDTOList[i].MediaType ?? MediaTypes.Document,
                                waSendMessageDTOList[i].MediaFileName ?? string.Empty
                            )
                            : string.Empty,
                    MessageType = ((int)waSendMessageDTOList[i].MessageType).ToString(),
                    DynamicLinkPart = waSendMessageDTOList[i].DynamicLinkPart,
                    ButtonVariables = CommonHelper.GetButtonVariablesString(
                        waSendMessageDTOList[i].ButtonVariables
                    ),
                    Id = $"{waSendMessageDTOList[i].Id}",
                    Address = addresses,
                    MediaFileLink = waSendMessageDTOList[i].MediaFileLink,
                };

                smsList.Add(sms);
            }

            var request = new VendorSendMessageRequest
            {
                Version = metaData!.Version,
                User = new VendorUser { ChannelType = metaData.ChannelType },
                Sms = smsList,
            };

            return request.Serialize();
        }

        ///<inheritdoc/>
        public async Task<string> GetVendorTokenAsync(
            ApplicationTypes applicationType,
            CancellationToken cancellationToken = default
        )
        {
            try
            {
                if (
                    _cachedTokens.TryGetValue(applicationType, out var cachedToken)
                    && _tokenExpiries.TryGetValue(applicationType, out var expiry)
                    && DateTime.Now
                        < expiry.AddMinutes(AppConstants.VENDOR_TOKEN_BUFFER_TIME_IN_MINS)
                )
                {
                    _logger.LogDebug(
                        "Using cached vendor token for {ApplicationType}",
                        applicationType
                    );
                    return cachedToken;
                }

                var tokenLock = _tokenLocks.GetOrAdd(applicationType, _ => new SemaphoreSlim(1, 1));
                await tokenLock.WaitAsync(cancellationToken);
                try
                {
                    if (
                        _cachedTokens.TryGetValue(applicationType, out cachedToken)
                        && _tokenExpiries.TryGetValue(applicationType, out expiry)
                        && DateTime.Now
                            < expiry.AddMinutes(AppConstants.VENDOR_TOKEN_BUFFER_TIME_IN_MINS)
                    )
                    {
                        _logger.LogDebug(
                            "Using cached vendor token for {ApplicationType}",
                            applicationType
                        );
                        return cachedToken;
                    }

                    var client = _httpClientFactory.CreateClient(AppConstants.WaMessageClient);

                    var basicToken = _configuration.GetValue<string>(
                        AppConstants.VENDOR_API_BASIC_TOKEN_KEY(applicationType)
                    );

                    var request = new HttpRequestMessage(
                        HttpMethod.Post,
                        $"{_configuration.GetValue<string>(AppConstants.VENDOR_API_TOKEN_URL_KEY)}"
                    );
                    request.Headers.Authorization = new AuthenticationHeaderValue(
                        AppConstants.Basic,
                        basicToken
                    );

                    var response = await client.SendAsync(request, cancellationToken);
                    response.EnsureSuccessStatusCode();

                    var content = await response.Content.ReadAsStringAsync(cancellationToken);
                    var tokenResponse = content.Deserialize<VendorTokenResponse>();

                    _cachedTokens[applicationType] = tokenResponse!.Token;
                    _tokenExpiries[applicationType] = tokenResponse.ExpiryDate;

                    _logger.LogInformation(
                        "Vendor token obtained successfully for {ApplicationType}",
                        applicationType
                    );

                    return tokenResponse.Token;
                }
                finally
                {
                    tokenLock.Release();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to get vendor token for {ApplicationType}",
                    applicationType
                );
                return string.Empty;
            }
        }

        ///<inheritdoc/>
        public async Task<VendorMessageResponse> SendMessageAsync(
            List<WaSendMessageDTO> waSendMessageDTOList,
            ApplicationTypes applicationType,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var token = await GetVendorTokenAsync(applicationType, cancellationToken);
                var requestBody = BuildSendMessageRequestBody(waSendMessageDTOList);
                _logger.LogInformation("Calling External Vendor API with body {Body}", requestBody);

                var client = _httpClientFactory.CreateClient(AppConstants.WaMessageClient);

                var sendWaMessageEndpoint = _configuration.GetValue<string>(
                    AppConstants.VENDOR_API_SEND_MESSAGE_URL_KEY
                );

                var request = new HttpRequestMessage(HttpMethod.Post, sendWaMessageEndpoint);
                request.Headers.Authorization = new AuthenticationHeaderValue(
                    AppConstants.Bearer,
                    token
                );
                request.Content = new StringContent(
                    requestBody,
                    Encoding.UTF8,
                    MediaTypeNames.Application.Json
                );

                var totalRecipients = waSendMessageDTOList.Sum(dto => dto.Recipients.Count);
                _logger.LogInformation(
                    "Sending {MessageCount} messages to {RecipientCount} total recipients",
                    waSendMessageDTOList.Count,
                    totalRecipients
                );

                var response = await client.SendAsync(request, cancellationToken);
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError(
                        "Vendor send message failed: {StatusCode} - {Content}",
                        response.StatusCode,
                        responseContent
                    );
                    return new VendorMessageResponse
                    {
                        ErrorMessage = responseContent,
                        Status = response.StatusCode.ToString(),
                    };
                }

                var res = responseContent.Deserialize<VendorMessageResponse>();

                _logger.LogInformation(
                    "Messages sent successfully. Received {GuidCount} GUIDs",
                    res?.MessageIds.Count ?? 0
                );
                return res!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send message via vendor API");
                return new VendorMessageResponse { ErrorMessage = ex.Message };
            }
        }
    }
}
