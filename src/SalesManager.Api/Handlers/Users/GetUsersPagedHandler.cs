using AutoMapper;
using MediatR;
using SalesManager.Api.Commands.Users;
using SalesManager.Domain.Common;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Users;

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

