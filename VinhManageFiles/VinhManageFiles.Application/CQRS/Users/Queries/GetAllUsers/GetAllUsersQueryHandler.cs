using MediatR;
using VinhManageFiles.Domain.Entities;
using VinhManageFiles.Domain.Interfaces;

namespace VinhManageFiles.Application.CQRS.Users.Queries.GetAllUsers;

public class GetAllUsersQueryHandler(IUserRepository userRepository) : 
    IRequestHandler<GetAllUsersQuery, IEnumerable<User>>
{
    private readonly IUserRepository _userRepository = userRepository;

    public async Task<IEnumerable<User>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetAllAsync();
        return users;
    }
}