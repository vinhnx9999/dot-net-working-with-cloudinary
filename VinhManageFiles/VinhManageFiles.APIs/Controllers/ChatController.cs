using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VinhManageFiles.Application.Common.Models.ChatDTOs;
using VinhManageFiles.Application.CQRS.Chats.Commands.CreateChat;
using VinhManageFiles.Application.CQRS.Chats.Commands.DeleteChat;
using VinhManageFiles.Application.CQRS.Chats.Commands.UpdateChat;
using VinhManageFiles.Application.CQRS.Chats.Queries.GetChatById;
using VinhManageFiles.Application.CQRS.Chats.Queries.GetChats;
using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.APIs.Controllers;

public class ChatController(IMediator mediator, IMapper mapper): BaseController(mediator, mapper)
{    

    [HttpGet("get-all")]
    public async Task<IActionResult> GetChats()
    {
        var userId = GetUserId();

        var chats = await _mediator.Send(new GetChatsQuery(userId));

        return Ok(chats);
    }

    [HttpGet("get")]
    public async Task<IActionResult> GetChat(Guid id)
    {
        var userId = GetUserId();

        var chat = await _mediator.Send(new GetChatByIdQuery(id, userId));

        if (chat == null)
        {
            return NotFound();
        }

        var chatDto = _mapper.Map<GetChatDto>(chat);

        return Ok(chatDto);
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateChat([FromBody] CreateChatDto createChatDto)
    {
        var chatRequest = _mapper.Map<VinhChat>(createChatDto);

        var usernames = createChatDto.UserNames;

        var creatorId = Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.Sid).Value);

        var chatResponse = await _mediator.Send(new CreateChatCommand(chatRequest, usernames, creatorId));

        return Ok(chatResponse.Id); // maybe return the entity of chat
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateChat([FromBody] UpdateChatDto updateChatDto)
    {
        var userId = GetUserId();

        var updatedChat = await _mediator.Send(new UpdateChatCommand(updateChatDto, userId));

        if (!updatedChat)
        {
            NotFound("Chat not found");
        }

        return Ok("Chat updated successfully.");
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> DeleteChat(Guid id)
    {
        var userId = GetUserId();

        var result = await _mediator.Send(new DeleteChatCommand(id, userId));

        if (!result)
        {
            // TODO: another response
            return NotFound("Chat not found or you do not have permissions to delete it.");
        }

        return Ok("Chat deleted successfully.");
    }
}
