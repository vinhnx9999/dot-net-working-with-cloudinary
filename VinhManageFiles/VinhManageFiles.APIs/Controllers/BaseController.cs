using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace VinhManageFiles.APIs.Controllers;

[EnableCors("AllowPolicy")]
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class BaseController(IMediator mediator, IMapper mapper) : ControllerBase
{
    protected readonly IMediator _mediator = mediator;
    protected readonly IMapper _mapper = mapper;

    protected Guid GetUserId()
    {
        string sid = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Sid)?.Value 
            ?? throw new ArgumentException("Token is invalid");

        return Guid.Parse(sid);
    }
    protected string? GetCurrentUserId()
    {
        return User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Sid)?.Value ?? null;
    }
}
