using System.Net;
using AutoMapper;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Common.Models;
using Landing.Domain.Enums;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;
using static Landing.Application.Features.Users.DTOs.UserDto;
using UserEntity = Landing.Domain.Entities.Accounting.Users.User;

namespace Landing.Application.Features.Users.Services;

public class UserManager(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IHasher hasher,
    IGenericSearchService genericSearchService,
    ILoggingService loggingService)
    : IUser
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    private readonly IHasher _hasher = hasher ?? throw new ArgumentNullException(nameof(hasher));

    private readonly IGenericSearchService _genericSearchService =
        genericSearchService ?? throw new ArgumentNullException(nameof(genericSearchService));

    private readonly ILoggingService _loggingService =
        loggingService ?? throw new ArgumentNullException(nameof(loggingService));

    #region ICrudService Implementation

    public async Task<OperationResult<object>> CreateAsync(UserCreateReq createDto)
    {
        var operationResult = new OperationResult<object>("CreateUser");
        try
        {
            var validationResult = await ValidateUserCreationAsync(createDto);
            if (!validationResult.Success)
            {
                return validationResult;
            }

            var userEntity = CreateUserEntity(createDto);
            var createResult = await _unitOfWork.CreateAsync(userEntity);
            if (!createResult)
            {
                _loggingService.LogSystemOperation("UserCreation", "Failed to create user in database", LogLevel.Error);
                return operationResult.Failed("خطا در ثبت اطلاعات", HttpStatusCode.BadRequest);
            }

            _loggingService.LogUserActivity("Anonymous", "Create", "User", null,
                $"Username: {createDto.Username}, Role: {createDto.Role}");
            return operationResult.Succeed("اطلاعات با موفقیت ثبت شد");
        }
        catch (Exception ex)
        {
            _loggingService.LogSystemOperation("UserCreation", $"Exception: {ex.Message}", LogLevel.Error);
            return operationResult.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<UserGetRes>> GetByIdAsync(Guid id)
    {
        var operationResult = new OperationResult<UserGetRes>("GetUserById");
        try
        {
            var userEntity = await _unitOfWork.GetAsync<UserEntity>(x => x.Id == id, true);
            if (userEntity is null)
            {
                return operationResult.Failed("اطلاعات کاربر یافت نشد", HttpStatusCode.NotFound);
            }

            var userDto = _mapper.Map<UserGetRes>(userEntity);
            return operationResult.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, userDto);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> UpdateAsync(Guid id, UserUpdateReq updateDto)
    {
        var operationResult = new OperationResult<object>("UpdateUser");
        try
        {
            var userEntity = await _unitOfWork.GetAsync<UserEntity>(x => x.Id == id, true);
            if (userEntity is null)
            {
                return operationResult.Failed("اطلاعات جهت بروزرسانی یافت نشد", HttpStatusCode.NotFound);
            }

            var validationResult = await ValidateUserUpdateAsync(id, updateDto);
            if (!validationResult.Success)
            {
                return validationResult;
            }

            var updatedUser = new UserEntity
            {
                Id = userEntity.Id,
                Name = updateDto.Name.Trim(),
                LastName = updateDto.LastName.Trim(),
                MobileNo = updateDto.MobileNo.Trim(),
                Username = updateDto.Username.ToLower().Trim(),
                Password = userEntity.Password,
                Active = updateDto.Active,
                UserRole = updateDto.Role,
                RefreshToken = userEntity.RefreshToken,
                RefreshTokenExpiration = userEntity.RefreshTokenExpiration,
                CreateDate = userEntity.CreateDate,
                ModifyDate = DateTime.UtcNow
            };
            var updateResult = await _unitOfWork.UpdateAsync(updatedUser);
            if (!updateResult)
            {
                return operationResult.Failed("خطا در بروزرسانی اطلاعات", HttpStatusCode.BadRequest);
            }

            return operationResult.Succeed("اطلاعات با موفقیت بروزرسانی شد");
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> DeleteAsync(Guid id)
    {
        var operationResult = new OperationResult<object>("DeleteUser");
        try
        {
            var userEntity = await _unitOfWork.GetAsync<UserEntity>(x => x.Id == id, true);
            if (userEntity is null)
            {
                return operationResult.Failed("اطلاعات جهت حذف وجود ندارد", HttpStatusCode.NotFound);
            }

            var deleteResult = await _unitOfWork.DeleteAsync<UserEntity>(id);
            if (!deleteResult)
            {
                return operationResult.Failed("خطا در حذف اطلاعات", HttpStatusCode.BadRequest);
            }

            return operationResult.Succeed("اطلاعات با موفقیت حذف شد");
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    #endregion

    #region ISearchService Implementation

    public async Task<OperationResult<List<UserGetDto>?>> SearchAsync(UserSearchDto searchDto, string? include,
        int skip,
        int take)
    {
        var operationResult = new OperationResult<List<UserGetDto>?>("SearchUser");
        try
        {
            var searchTerms = _genericSearchService.CreateDictionaryFromDto(searchDto);
            var result = await _genericSearchService.SearchAsync<UserEntity>(
                searchTerms, include, true, skip, take);
            var userDtos = _mapper.Map<List<UserGetDto>>(result);
            return operationResult.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, userDtos);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در جستجو", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<int>> SearchCountAsync(UserSearchDto searchDto, string? include)
    {
        var operationResult = new OperationResult<int>("SearchUserCount");
        try
        {
            var searchTerms = _genericSearchService.CreateDictionaryFromDto(searchDto);
            var count = await _genericSearchService.CountAsync<UserEntity>(
                searchTerms, include);
            return operationResult.Succeed("تعداد با موفقیت محاسبه شد", HttpStatusCode.OK, count);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در محاسبه تعداد", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    #endregion

    #region IUser Specific Methods

    public async Task<OperationResult<LoginRes?>> LoginAsync(UserLoginReq loginRequest)
    {
        var operationResult = new OperationResult<LoginRes?>("Login");
        try
        {
            var userEntity = await GetUserByUsernameAsync(loginRequest.Username);
            if (userEntity is null)
            {
                _loggingService.LogSecurityEvent("Anonymous", "LoginAttempt", null,
                    $"Username not found: {loginRequest.Username}");
                return operationResult.Failed("نام کاربری وارد شده صحیح نیست", HttpStatusCode.NotFound);
            }

            if (!userEntity.Active)
            {
                _loggingService.LogSecurityEvent(userEntity.Id.ToString(), "LoginAttempt", null, "Account deactivated");
                return operationResult.Failed("دسترسی شما قطع شده است", HttpStatusCode.Forbidden);
            }

            var passwordValidationResult = ValidatePassword(userEntity.Password, loginRequest.Password);
            if (!passwordValidationResult.IsValid)
            {
                _loggingService.LogSecurityEvent(userEntity.Id.ToString(), "LoginAttempt", null, "Invalid password");
                return operationResult.Failed("اطلاعات وارد شده صحیح نیست");
            }

            var loginResponse = CreateLoginResponse(userEntity, passwordValidationResult.NeedsUpgrade);
            _loggingService.LogUserActivity(
                userEntity.Id.ToString(),
                "Login",
                "User",
                userEntity.Id.ToString(),
                $"Role: {userEntity.UserRole}");
            var message = $"{userEntity.Name} {userEntity.LastName} عزیز خوش آمدید";
            return operationResult.Succeed(message, HttpStatusCode.OK, loginResponse);
        }
        catch (Exception ex)
        {
            _loggingService.LogSystemOperation("Login", $"Exception: {ex.Message}", LogLevel.Error);
            return operationResult.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> ChangePasswordAsync(ChangePasswordDto changePasswordRequest)
    {
        var operationResult = new OperationResult<object>("ChangePassword");
        try
        {
            var userEntity = await _unitOfWork.GetAsync<UserEntity>(x => x.Id == changePasswordRequest.UserId, true);
            if (userEntity is null)
            {
                _loggingService.LogSecurityEvent(changePasswordRequest.UserId.ToString(), "PasswordChange", null,
                    "User not found");
                return operationResult.Failed("کاربر یافت نشد", HttpStatusCode.NotFound);
            }

            var updatedUser = new UserEntity
            {
                Id = userEntity.Id,
                Name = userEntity.Name,
                LastName = userEntity.LastName,
                MobileNo = userEntity.MobileNo,
                Username = userEntity.Username,
                Password = _hasher.Hash(changePasswordRequest.NewPassword),
                Active = userEntity.Active,
                UserRole = userEntity.UserRole,
                RefreshToken = userEntity.RefreshToken,
                RefreshTokenExpiration = userEntity.RefreshTokenExpiration,
                CreateDate = userEntity.CreateDate,
                ModifyDate = DateTime.UtcNow
            };
            var updateResult = await _unitOfWork.UpdateAsync(updatedUser);
            if (!updateResult)
            {
                _loggingService.LogSystemOperation("PasswordChange", "Failed to update password in database",
                    LogLevel.Error);
                return operationResult.Failed("خطا در بروزرسانی رمز عبور جدید");
            }

            _loggingService.LogSecurityEvent(userEntity.Id.ToString(), "PasswordChange", null,
                "Password changed successfully");
            return operationResult.Succeed("رمز عبور جدید با موفقیت ثبت شد");
        }
        catch (Exception ex)
        {
            _loggingService.LogSystemOperation("PasswordChange", $"Exception: {ex.Message}", LogLevel.Error);
            return operationResult.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<UserGetRes?>> GetProfileAsync(Guid userId)
    {
        var operationResult = new OperationResult<UserGetRes?>("GetProfile");
        try
        {
            var userEntity = await _unitOfWork.GetAsync<UserEntity>(x => x.Id == userId, true);
            if (userEntity is null)
            {
                return operationResult.Failed("اطلاعات کاربر یافت نشد", HttpStatusCode.NotFound);
            }

            var userDto = _mapper.Map<UserGetRes>(userEntity);
            return operationResult.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, userDto);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<bool>> RevokeUserAsync(Guid userId)
    {
        var operationResult = new OperationResult<bool>("RevokeUser");
        try
        {
            var userEntity = await _unitOfWork.GetAsync<UserEntity>(x => x.Id == userId, true);
            if (userEntity is null)
            {
                return operationResult.Failed("اطلاعات کاربر یافت نشد");
            }

            var updatedUser = new UserEntity
            {
                Id = userEntity.Id,
                Name = userEntity.Name,
                LastName = userEntity.LastName,
                MobileNo = userEntity.MobileNo,
                Username = userEntity.Username,
                Password = userEntity.Password,
                Active = userEntity.Active,
                UserRole = userEntity.UserRole,
                RefreshToken = null,
                RefreshTokenExpiration = null,
                CreateDate = userEntity.CreateDate,
                ModifyDate = DateTime.UtcNow
            };
            var updateResult = await _unitOfWork.UpdateAsync(updatedUser);
            if (!updateResult)
            {
                return operationResult.Failed("خطا در بروزرسانی اطلاعات");
            }

            return operationResult.Succeed("خروج با موفقیت انجام شد", true);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<LoginRes?>> GetUserByRefreshTokenAsync(string refreshToken)
    {
        var operationResult = new OperationResult<LoginRes?>("GetUserByRefreshToken");
        try
        {
            var userEntity = await _unitOfWork
                .GetAsync<UserEntity>(x => x.RefreshToken == refreshToken, true);
            if (userEntity is null)
            {
                return operationResult.Failed("اطلاعات کاربر یافت نشد", HttpStatusCode.NotFound);
            }

            var loginResponse = _mapper.Map<LoginRes>(userEntity);
            return operationResult.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, loginResponse);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> UpdateRefreshTokenAsync(Guid userId, string refreshToken,
        DateTime refreshTokenExpire)
    {
        var operationResult = new OperationResult<object>("UpdateRefreshToken");
        try
        {
            var userEntity = await _unitOfWork.GetAsync<UserEntity>(x => x.Id == userId, true);
            if (userEntity is null)
            {
                return operationResult.Failed("کاربر یافت نشد", HttpStatusCode.NotFound);
            }

            var updatedUser = new UserEntity
            {
                Id = userEntity.Id,
                Name = userEntity.Name,
                LastName = userEntity.LastName,
                MobileNo = userEntity.MobileNo,
                Username = userEntity.Username,
                Password = userEntity.Password,
                Active = userEntity.Active,
                UserRole = userEntity.UserRole,
                RefreshToken = refreshToken,
                RefreshTokenExpiration = refreshTokenExpire,
                CreateDate = userEntity.CreateDate,
                ModifyDate = DateTime.UtcNow
            };
            var updateResult = await _unitOfWork.UpdateAsync(updatedUser);
            if (!updateResult)
            {
                return operationResult.Failed("خطا در بروزرسانی اطلاعات توکن");
            }

            return operationResult.Succeed("عملیات با موفقیت انجام شد");
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<UserGetRes>?>> GetUsersAsync(Guid? roleId, Guid? userId, int take, int skip)
    {
        var operationResult = new OperationResult<List<UserGetRes>?>("GetUsers");
        try
        {
            if (take <= 0 || skip < 0)
            {
                return operationResult.Failed("تنظیمات صفحه بندی به اشتباه انجام شده", HttpStatusCode.BadRequest);
            }

            var userEntities = await _unitOfWork.GetAllAsync<UserEntity>();
            var filteredUsers = FilterUsers(userEntities, userId);
            var enumerable = filteredUsers.ToList();
            if (enumerable.Count == 0)
            {
                return operationResult.Failed("اطلاعات یافت نشد", HttpStatusCode.OK);
            }

            var paginatedUsers = enumerable.Skip(skip).Take(take).ToList();
            var userDtos = _mapper.Map<List<UserGetRes>>(paginatedUsers);
            return operationResult.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, userDtos);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    #endregion

    #region Private Helper Methods

    private async Task<OperationResult<object>> ValidateUserCreationAsync(UserCreateReq createDto)
    {
        if (!Enum.IsDefined(typeof(UserRole), createDto.Role))
        {
            _loggingService.LogBusinessRuleViolation("Anonymous", "User", "ValidRole",
                $"Invalid role: {createDto.Role}");
            return new OperationResult<object>("ValidateUserCreation")
                .Failed("نقش کاربر معتبر نیست", HttpStatusCode.BadRequest);
        }

        var existingUser = await _unitOfWork.GetAsync<UserEntity>(
            x => x.Username.ToLower() == createDto.Username.ToLower(), true);
        if (existingUser is not null)
        {
            _loggingService.LogBusinessRuleViolation("Anonymous", "User", "UniqueUsername",
                $"Username: {createDto.Username}");
            return new OperationResult<object>("ValidateUserCreation")
                .Failed("نام کاربری ای مشابه با نام کاربری شما وجود دارد لطفا نام کاربری دیگری انتخاب کنید",
                    HttpStatusCode.BadRequest);
        }

        return new OperationResult<object>("ValidateUserCreation").Succeed("Validation successful");
    }

    private async Task<OperationResult<object>> ValidateUserUpdateAsync(Guid userId, UserUpdateReq updateDto)
    {
        if (!Enum.IsDefined(typeof(UserRole), updateDto.Role))
        {
            return new OperationResult<object>("ValidateUserUpdate")
                .Failed("نقش کاربر معتبر نیست", HttpStatusCode.BadRequest);
        }

        var existingUser = await _unitOfWork.GetAsync<UserEntity>(x => x.Id == userId, true);
        if (existingUser is null)
        {
            return new OperationResult<object>("ValidateUserUpdate")
                .Failed("کاربر یافت نشد", HttpStatusCode.NotFound);
        }

        if (!string.Equals(updateDto.Username, existingUser.Username, StringComparison.CurrentCultureIgnoreCase))
        {
            var usernameExists = await _unitOfWork.ExistsAsync<UserEntity>(x =>
                x.Username.Equals(updateDto.Username, StringComparison.CurrentCultureIgnoreCase));
            if (usernameExists)
            {
                return new OperationResult<object>("ValidateUserUpdate")
                    .Failed("نام کاربری ای مشابه با نام کاربری شما وجود دارد لطفا نام کاربری دیگری انتخاب کنید",
                        HttpStatusCode.BadRequest);
            }
        }

        if (!string.Equals(updateDto.MobileNo, existingUser.MobileNo, StringComparison.CurrentCultureIgnoreCase))
        {
            var mobileExists = await _unitOfWork.ExistsAsync<UserEntity>(x => x.MobileNo == updateDto.MobileNo);
            if (mobileExists)
            {
                return new OperationResult<object>("ValidateUserUpdate")
                    .Failed("این شماره موبایل قبلا ثبت شده است", HttpStatusCode.BadRequest);
            }
        }

        return new OperationResult<object>("ValidateUserUpdate").Succeed("Validation successful");
    }

    private UserEntity CreateUserEntity(UserCreateReq createDto)
    {
        return new UserEntity
        {
            Name = createDto.Name.Trim(),
            LastName = createDto.LastName.Trim(),
            MobileNo = createDto.MobileNo,
            Username = createDto.Username.ToLower().Trim(),
            Password = _hasher.Hash(createDto.Password),
            Active = true,
            UserRole = createDto.Role,
        };
    }

    private async Task<UserEntity?> GetUserByUsernameAsync(string username)
    {
        return await _unitOfWork.GetAsync<UserEntity>(
            x => x.Username.ToLower().Trim() == username.ToLower().Trim(), true);
    }

    private (bool IsValid, bool NeedsUpgrade) ValidatePassword(string hashedPassword, string plainPassword)
    {
        var (isValid, needsUpgrade) = _hasher.Check(hashedPassword, plainPassword);
        return (isValid, needsUpgrade);
    }

    private static LoginRes CreateLoginResponse(UserEntity userEntity, bool needsUpgrade)
    {
        return new LoginRes
        {
            Id = userEntity.Id,
            Name = userEntity.Name,
            LastName = userEntity.LastName,
            MobileNo = userEntity.MobileNo,
            Username = userEntity.Username,
            Active = userEntity.Active,
            Role = userEntity.UserRole,
            PasswordNeedUpgrade = needsUpgrade
        };
    }

    private static IEnumerable<UserEntity> FilterUsers(
        IEnumerable<UserEntity> users,
        Guid? userId)
    {
        var filteredUsers = users;
        if (userId.HasValue)
        {
            filteredUsers = filteredUsers.Where(x => x.Id == userId.Value);
        }

        return filteredUsers;
    }

    #endregion
}