using LocalMindApi.DTOs;
using LocalMindApi.Models.Users;
using LocalMindApi.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace LocalMindApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            this._userService = userService;
        }

        [HttpPost]
        public async ValueTask<ActionResult<User>> PostUserAsync([FromBody] UserDto userDto)
        {
            UserDto createdUser =
                await this._userService.AddUserAsync(userDto);

            return StatusCode(201, userDto);
        }

        [HttpGet]
        public ActionResult<IQueryable<UserDto>> GetAllUsers()
        {
            IQueryable<UserDto> users =
                this._userService.RetrieveAllUsers();

            var usersAsList = users.ToList();

            return Ok(users);
        }
    }
}
