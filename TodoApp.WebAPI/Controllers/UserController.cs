using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.DTOs.User;
using TodoApp.Application.Services.Interfaces;

namespace TodoApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {

        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: api/todo/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<UserDto>> GetById(Guid id)
        {
            var user = await _userService.GetByIdAsync(id);

            if (user == null)
                return NotFound();

            return Ok(user);

        }

        // Register Funtion / Create Funciton
        // POST: api/todo
        [HttpPost("register")]
        public async Task<ActionResult<Guid>> RegisterUser([FromBody] RegisterRequestDto request)
        {
            var id = await _userService.CreateAsync(request);
            // bu userdto özelliklerine ait (email) kullanıcı yok ise dönüş tipi string olarak login fonksiyonu çalışsın. Kayıt olur olmaz login yapılmış olur.
            return CreatedAtAction(nameof(GetById), new { id }, id);

        }

        // [FromBody]  only for post and put requests
        // POST: api/

        [HttpPost("login")]
        public async Task<ActionResult<string>> LoginUser([FromBody] LoginRequestDto request)
        {
            var token = await _userService.LoginAsync(request);
            return Ok(token);
        }
        // general User user object for loginned user

        // register(UserDto request) function for new user and save the full name and password in function (user.PasswordHash = request.Password)
        // login(UserDto request) function for log in and check the password with user.PasswordHash == request.Password bla bla and return a token (JWT)
        // create a token function for JWT

        // open a file name of UserDbContext and use Microsoft.entity.framework and create dbcontext<User> Users
    }
}
