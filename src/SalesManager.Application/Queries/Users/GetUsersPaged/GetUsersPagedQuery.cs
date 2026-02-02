using MediatR;
using SalesManager.Application.Common;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Users.GetUsersPaged;

public class GetUsersPagedQuery : IRequest<PagedResult<UserDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
