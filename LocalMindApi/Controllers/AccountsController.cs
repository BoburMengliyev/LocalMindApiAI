using LocalMindApi.Helpers;
using LocalMindApi.Models.UserCredentials;
using LocalMindApi.Models.UserTokens;
using LocalMindApi.Services.Accounts;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LocalMindApi.Controllers
{
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountsController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost("api/login")]
        public async ValueTask<ActionResult<UserToken>> LoginAsync([FromBody] UserCredential userCredential)
        {
            UserToken userToken =
                await this._accountService.LoginAsync(userCredential);

            return Ok(userToken);
        }

        //[HttpGet("api/hash-password")]
        //public string HashPassword([FromQuery] string password)
        //{
        //    return HashingHelper.GetHash(password);
        //}

        //[HttpGet("api/validate-hash")]
        //public bool ValidateHash(
        //    [FromQuery] string password,
        //    [FromQuery] string hashedValue)
        //{
        //    return HashingHelper.IsHashValid(password, hashedValue);
        //}
    }
}
