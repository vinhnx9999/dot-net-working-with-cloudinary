using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VinhManageFiles.Application.Common.Interfaces;
using VinhManageFiles.Application.Common.Models.UserDTOs;
using VinhManageFiles.Application.CQRS.Users.Commands.AddUser;
using VinhManageFiles.Application.CQRS.Users.Commands.DeleteUser;
using VinhManageFiles.Application.CQRS.Users.Commands.SignIn;
using VinhManageFiles.Application.CQRS.Users.Commands.UpdateUser;
using VinhManageFiles.Application.CQRS.Users.Queries.GetAllUsers;
using VinhManageFiles.Application.CQRS.Users.Queries.GetUserById;
using VinhManageFiles.Application.CQRS.Users.Queries.GetUserByUserName;
using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.APIs.Controllers;

public class AccountController(ICookieService cookieService, IMediator mediator, IMapper mapper) : BaseController(mediator, mapper)
{
    private readonly ICookieService _cookieService = cookieService;

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll() // TODO: only for admins 
    {
        var users = await _mediator.Send(new GetAllUsersQuery());

        return Ok(users.Select(user => _mapper.Map<GetUserDto>(user)));
    }

    // Get Current GetUser
    [HttpGet("get")]
    public async Task<IActionResult> Get()
    {
        var id = GetUserId();
        var user = await _mediator.Send(new GetUserByIdQuery(id));

        return Ok(_mapper.Map<GetUserDto>(user));
    }

    [AllowAnonymous]
    [HttpGet("get-by-user-name/{userName}")]
    public async Task<IActionResult> GetByUsername(string userName)
    {
        var user = await _mediator.Send(new GetUserByUserNameQuery(userName.ToLowerInvariant()));

        if (user == null)
        {
            return NotFound("User not found");
        }

        return Ok(_mapper.Map<GetUserDto>(user));
    }

    [AllowAnonymous]
    [HttpPost("sign-up")]
    public async Task<IActionResult> SignUp([FromBody] CreateUserDto? signUpDto)
    {
        if (signUpDto == null)
        {
            return BadRequest("Invalid user data.");
        }

        signUpDto.UserName = signUpDto.UserName.ToLowerInvariant();
        var token = await _mediator.Send(new AddUserCommand(signUpDto));

        if (token == null)
        {
            return BadRequest("Failed to register user.");
        }

        _cookieService.Append("token", token);

        return Ok(new { message = "User signed up successfully." });
    }

    [AllowAnonymous]
    [HttpPost("sign-in")]
    public async Task<IActionResult> SignIn([FromBody] SignInDto? signInDto)
    {
        if (signInDto == null)
        {
            return BadRequest("Invalid user data.");
        }

        signInDto.Username = signInDto.Username.ToLowerInvariant();
        var token = await _mediator.Send(new SignInCommand(signInDto));

        if (token == null)
        {
            return Unauthorized("Invalid username or password.");
        }

        _cookieService.Append("token", token);

        return Ok(new { message = "You signed in successfully." });
    }

    [HttpPost("sign-out")]
    public new IActionResult SignOut()
    {
        _cookieService.Delete("token");

        return Ok(new { message = "User signed out successfully." });
    }

    [HttpGet("is-authenticated")]
    public IActionResult IsAuthenticated()
    {
        return Ok(User.Identity?.IsAuthenticated);
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] UpdateUserDto? updateUserDto)
    {
        try
        {
            var user = _mapper.Map<User>(updateUserDto);
            user.Id = GetUserId();

            var result = await _mediator.Send(new UpdateUserCommand(user));

            if (!result)
            {
                return NotFound("User not found.");
            }

            return Ok(new { message = "User data updated successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete()
    {
        try
        {
            var guidId = GetUserId();
            var result = await _mediator.Send(new DeleteUserCommand(guidId));

            if (!result)
            {
                return NotFound("User not found.");
            }

            _cookieService.Delete("token");

            return Ok(new { message = "User deleted successfully." });
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
