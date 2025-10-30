using MediatR;
using VinhManageFiles.Domain.Entities;
using VinhManageFiles.Domain.Interfaces;

namespace VinhManageFiles.Application.CQRS.Users.Queries.GetUserByUserName;

public record GetUserByUserNameQuery(string Username) : IRequest<User?>;

public class GetUserByUserNameQueryHandler(IUserRepository userRepository) : 
    IRequestHandler<GetUserByUserNameQuery, User?>
{
    private readonly IUserRepository _userRepository = userRepository;

    public async Task<User?> Handle(GetUserByUserNameQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByUserNameAsync(request.Username);

        return user;
    }
}