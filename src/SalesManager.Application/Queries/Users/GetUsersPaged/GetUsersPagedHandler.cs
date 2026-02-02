using AutoMapper;
using MediatR;
using SalesManager.Application.Common;
using SalesManager.Application.DTOs;
using SalesManager.Application.Interfaces;

namespace SalesManager.Application.Queries.Users.GetUsersPaged;

public class GetUsersPagedHandler : IRequestHandler<GetUsersPagedQuery, PagedResult<UserDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public GetUsersPagedHandler(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<UserDto>> Handle(GetUsersPagedQuery request, CancellationToken cancellationToken)
    {
        var pagedUsers = await _userRepository.GetPagedAsync(request.Page, request.PageSize);
        var userDtos = _mapper.Map<IEnumerable<UserDto>>(pagedUsers.Items);
        
        return new PagedResult<UserDto>(
            userDtos,
            pagedUsers.TotalCount,
            pagedUsers.CurrentPage,
            pagedUsers.PageSize
        );
    }
}
