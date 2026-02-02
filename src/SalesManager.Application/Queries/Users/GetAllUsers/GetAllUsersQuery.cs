using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Users.GetAllUsers;

public class GetAllUsersQuery : IRequest<IEnumerable<UserDto>>
{
}
