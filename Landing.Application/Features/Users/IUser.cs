using Landing.Application.Common.Interfaces;
using Landing.Application.Common.Models;
using Landing.Application.Features.Users.DTOs;
using static Landing.Application.Features.Users.DTOs.UserDto;
namespace Landing.Application.Features.Users;
public interface IUser : ICrudService<Domain.Entities.Accounting.Users.User, UserDto.UserCreateReq, UserDto.UserUpdateReq, UserDto.UserGetRes>,
                         ISearchService<Domain.Entities.Accounting.Users.User, UserDto.UserSearchDto, UserDto.UserGetDto>
{
    Task<OperationResult<LoginRes?>> LoginAsync(UserLoginReq loginRequest);
    Task<OperationResult<object>> ChangePasswordAsync(ChangePasswordDto changePasswordRequest);
    Task<OperationResult<UserGetRes?>> GetProfileAsync(Guid userId);
    Task<OperationResult<bool>> RevokeUserAsync(Guid userId);
    Task<OperationResult<LoginRes?>> GetUserByRefreshTokenAsync(string refreshToken);
    Task<OperationResult<object>> UpdateRefreshTokenAsync(Guid userId, string refreshToken, DateTime refreshTokenExpire);
    Task<OperationResult<List<UserGetRes>?>> GetUsersAsync(Guid? roleId, Guid? userId, int take, int skip);
}