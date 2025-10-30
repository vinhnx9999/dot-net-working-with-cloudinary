using MediatR;
using VinhManageFiles.Domain.Entities;
using VinhManageFiles.Domain.Interfaces;

namespace VinhManageFiles.Application.CQRS.Users.Queries.GetUserById;

public class GetUserByIdQueryHandler(IUserRepository userRepository) : IRequestHandler<GetUserByIdQuery, User?>
{
    private readonly IUserRepository _userRepository = userRepository;

    public async Task<User?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);
        return user;
    }
}
