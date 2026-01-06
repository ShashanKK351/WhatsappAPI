using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using WhatsAppNotificationAPI.Common.Constants;
using WhatsAppNotificationAPI.Common.DTOs.Requests;
using WhatsAppNotificationAPI.Common.DTOs.Responses;
using WhatsAppNotificationAPI.Common.Enums;
using WhatsAppNotificationAPI.Core.Interfaces.Services;

namespace WhatsAppNotificationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserController"/> class.
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="userService"></param>
        public UserController(IConfiguration configuration, IUserService userService)
        {
            _configuration = configuration;
            _userService = userService;
        }

        /// <summary>
        /// Creates a new JWT token base on the configured symmetric keys.
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="username"></param>
        /// <param name="applicationType"></param>
        /// <returns></returns>
        private string GenerateToken(Guid appId, string username, ApplicationTypes applicationType)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var issuer = _configuration.GetValue<string>(AppConstants.JWT_ISSUER_CONFIG_KEY);
            var audience = _configuration.GetValue<string>(AppConstants.JWT_AUDIENCE_CONFIG_KEY);
            var key = Encoding.ASCII.GetBytes(
                _configuration.GetValue<string>(AppConstants.JWT_SECRET_KEY_CONFIG_KEY)!
            );
            var expires = DateTime.Now.AddHours(
                _configuration.GetValue<int>(AppConstants.JWT_EXPIRES_AT_CONFIG_KEY)
            );

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, appId.ToString()), // Will be Used to identify app in requests
                new Claim(ClaimTypes.Name, username), // Username for logging
                new Claim(AppConstants.ApplicationType, applicationType.ToString()), // App Type
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Unique token ID
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expires,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                ),
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        /// <summary>
        /// Authenticates a user and returns a JWT token
        /// </summary>
        /// <param name="User"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("GetToken")]
        [AllowAnonymous]
        public async Task<IActionResult> GetToken(
            GetTokenDTO User,
            CancellationToken cancellationToken
        )
        {
            var userDetails = await _userService.AuthenticateUserAsync(User, cancellationToken);

            return (userDetails != null && userDetails.IsAuthenticated)
                ? Ok(
                    GenerateToken(userDetails.UserAppId, User.UserName, userDetails.ApplicationType)
                )
                : Unauthorized();
        }

        /// <summary>
        /// Registers a new user for WhatsApp notification
        /// </summary>
        /// <param name="userRegistrationDTO">DTO containing user details</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost("RegisterUser")]
        public async Task<IActionResult> RegisterUser(
            [FromBody] UserRegistrationDTO userRegistrationDTO,
            CancellationToken cancellationToken
        )
        {
            bool IsUserRegisteredSuccessfully = await _userService.RegisterUserAsync(
                userRegistrationDTO,
                cancellationToken
            );

            return IsUserRegisteredSuccessfully
                ? new OkObjectResult(
                    $"The User/App with Name {userRegistrationDTO.AppName} was registered Successfully"
                )
                : new BadRequestObjectResult(
                    $"Something went wrong while registering User/App with Name {userRegistrationDTO.AppName}"
                );
        }
    }
}
