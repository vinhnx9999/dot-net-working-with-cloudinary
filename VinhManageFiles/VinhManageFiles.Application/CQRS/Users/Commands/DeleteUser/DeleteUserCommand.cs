using MediatR;
using VinhManageFiles.Domain.Interfaces;

namespace VinhManageFiles.Application.CQRS.Users.Commands.DeleteUser;

public record DeleteUserCommand(Guid? Id) : IRequest<bool>;

public class DeleteUserCommandHandler(IUserRepository userRepository) : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly IUserRepository _userRepository = userRepository;

    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == null) return false;

        var result = await _userRepository.DeleteAsync(request.Id ?? Guid.NewGuid());
        return result;
    }
}