using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sql_bankAPI7.Data;
using Sql_bankAPI7.Features.CQRS.Auth.Commande.DeleteAuth;
using Sql_bankAPI7.Features.CQRS.Auth.Commande.LoginAuth;
using Sql_bankAPI7.Features.CQRS.Auth.Commande.RegisterAuth;
using Sql_bankAPI7.Features.CQRS.Auth.Queries.GetAllUsers;
using Sql_bankAPI7.Features.CQRS.Auth.Queries.GetUserById;
using Sql_bankAPI7.Models;

namespace Sql_bankAPI7.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        public readonly IMediator _mediator;

        //private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context, IMediator mediator)
        {
            //_context = context;
            _mediator = mediator;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(string username, string password)
        {
            // Implement your registration logic here
            // For example, create a new user and save it to the database
            var user = new User
            {
                Username = username,
                Password = password // In a real application, make sure to hash the password before storing it
            };
            var result = await _mediator.Send(new RegisterAuthCommande { Username = username, Password = password });
            return Ok(new { message = result });
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(string username, string password)
        {
            // Implement your login logic here
            // For example, check if the user exists and the password is correct
            var result = await _mediator.Send(new LoginAuthCommande { Username = username, Password = password });
            return Ok(new { userId = result });
        }
        [HttpGet("users")]
        public IActionResult GetUsers()
        {
            //var users = _context.Users.ToList();
            var users = _mediator.Send(new GetUesrsQuery()).Result;
            return Ok(users);
        }
        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            try
            {
                var user = await _mediator.Send(new GetUserByIdQurey { UserId = id });
                return Ok(user);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _mediator.Send(new DeleteUserCommande { UserId = id });
            if (result)
            {
                return Ok(new { message = "User deleted successfully" });
            }
            return NotFound(new { message = "User not found" });
        }
    }
}
