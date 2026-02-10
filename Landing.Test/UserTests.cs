using System.Net;
using Landing.Application.Common.Models;
using Landing.Application.Features.Users;
using Landing.Application.Features.Users.DTOs;
using Landing.Domain.Enums;
using Moq;
namespace Landing.Test;
public class UserTests
{
    [Fact]
    public async Task User_Create()
    {
        var mockUserService = new Mock<IUser>();
        var userCreateValues = new UserDto.UserCreateReq()
        {
            Name = "Name",
            LastName = "LastName",
            MobileNo = "09121111111",
            Username = "Username",
            Password = "P@ssw0rd",
            Role = UserRole.SystemAdministrator
        };
        mockUserService.Setup(x => x.CreateAsync(userCreateValues))
            .ReturnsAsync(new OperationResult<object>("CreateUserSuccess")
                .Succeed("اطلاعات با موفقیت ذخیره شد"));
        var userService = mockUserService.Object;
        var createUserResult = await userService.CreateAsync(userCreateValues);
        Assert.NotNull(createUserResult);
        Assert.True(createUserResult.Success);
    }
    [Fact]
    public async Task User_Update()
    {
        var mockUserService = new Mock<IUser>();
        var userId = Guid.NewGuid();
        var updateValues = new UserDto.UserUpdateReq()
        {
            Name = "Name",
            LastName = "LastName",
            MobileNo = "09121111111",
            Username = "Username",
            Active = false,
            Role = UserRole.SystemAdministrator
        };
        mockUserService.Setup(x => x.UpdateAsync(userId, updateValues))
            .ReturnsAsync(new OperationResult<object>("UpdateUser")
                .Succeed("اطلاعات با موفقیت بروزرسانی شد"));
        var userService = mockUserService.Object;
        var updateUserResult = await userService.UpdateAsync(userId, updateValues);
        Assert.NotNull(updateUserResult);
        Assert.True(updateUserResult.Success);
    }
    [Fact]
    public async Task User_Delete()
    {
        var mockUserService = new Mock<IUser>();
        var userId = Guid.NewGuid();
        mockUserService.Setup(x => x.DeleteAsync(userId))
            .ReturnsAsync(new OperationResult<object>("DeleteUserSuccess")
                .Succeed("حذف اطلاعات با موفقیت انجام شد"));
        var userService = mockUserService.Object;
        var deleteUserResult = await userService.DeleteAsync(userId);
        Assert.NotNull(deleteUserResult);
        Assert.True(deleteUserResult.Success);
    }
    [Fact]
    public async Task User_Login()
    {
        var mockUserService = new Mock<IUser>();
        var loginValues = new UserDto.UserLoginReq()
        {
            Username = "Username",
            Password = "P@ssw0rd",
        };
        var loginResponse = new UserDto.LoginRes()
        {
            Username = loginValues.Username,
            Name = "Name",
            LastName = "LastName",
            MobileNo = "09121111111",
            Role = UserRole.SystemAdministrator,
            RoleDisplayName = "System Administrator"
        };
        mockUserService.Setup(x => x.LoginAsync(loginValues))
            .ReturnsAsync(new OperationResult<UserDto.LoginRes?>("Login")
                .Succeed("محد کرمی عزیز خوش آمدید", HttpStatusCode.OK, loginResponse));
        var userService = mockUserService.Object;
        var loginResult = await userService.LoginAsync(loginValues);
        Assert.NotNull(loginResult);
        Assert.True(loginResult.Success);
        Assert.NotNull(loginResult.Object);
        Assert.Equal(loginValues.Username, loginResult.Object.Username);
        Assert.Equal("Name", loginResult.Object.Name);
        Assert.Equal("LastName", loginResult.Object.LastName);
        Assert.Equal("09121111111", loginResult.Object.MobileNo);
        Assert.Equal(UserRole.SystemAdministrator, loginResult.Object.Role);
        Assert.Equal("System Administrator", loginResult.Object.RoleDisplayName);
    }
    [Fact]
    public async Task User_Login_Failed()
    {
        var mockUserService = new Mock<IUser>();
        var loginValues = new UserDto.UserLoginReq()
        {
            Username = "InvalidUser",
            Password = "WrongPassword",
        };
        mockUserService.Setup(x => x.LoginAsync(loginValues))!
            .ReturnsAsync(new OperationResult<UserDto.LoginRes>("Login")
                .Failed("نام کاربری یا رمز عبور اشتباه است", HttpStatusCode.Unauthorized));
        var userService = mockUserService.Object;
        var loginResult = await userService.LoginAsync(loginValues);
        Assert.NotNull(loginResult);
        Assert.False(loginResult.Success);
        Assert.Equal(HttpStatusCode.Unauthorized, loginResult.Status);
    }
    [Fact]
    public async Task User_GetUsers()
    {
        var mockUserService = new Mock<IUser>();
        var take = 10;
        var skip = 0;
        var usersList = new List<UserDto.UserGetRes>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "User1",
                LastName = "LastName1",
                Username = "user1",
                MobileNo = "09121111111",
                UserRole = UserRole.SystemAdministrator,
                Active = true
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "User2",
                LastName = "LastName2",
                Username = "user2",
                MobileNo = "09122222222",
                UserRole = UserRole.SystemAdministrator,
                Active = true
            }
        };
        mockUserService.Setup(x => x.GetUsersAsync(null, null, take, skip))!
            .ReturnsAsync(new OperationResult<List<UserDto.UserGetRes>>("GetUsers")
                .Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, usersList));
        var userService = mockUserService.Object;
        var getUsersResult = await userService.GetUsersAsync(null, null, take, skip);
        Assert.NotNull(getUsersResult);
        Assert.True(getUsersResult.Success);
        Assert.NotNull(getUsersResult.Object);
        Assert.Equal(2, getUsersResult.Object.Count);
    }
    [Fact]
    public async Task User_ChangePassword()
    {
        var mockUserService = new Mock<IUser>();
        var changePasswordRequest = new UserDto.ChangePasswordDto()
        {
            UserId = Guid.NewGuid(),
            NewPassword = "NewPassword123"
        };
        mockUserService.Setup(x => x.ChangePasswordAsync(changePasswordRequest))
            .ReturnsAsync(new OperationResult<object>("ChangePassword")
                .Succeed("رمز عبور با موفقیت تغییر یافت"));
        var userService = mockUserService.Object;
        var changePasswordResult = await userService.ChangePasswordAsync(changePasswordRequest);
        Assert.NotNull(changePasswordResult);
        Assert.True(changePasswordResult.Success);
    }
    [Fact]
    public async Task User_GetProfile()
    {
        var mockUserService = new Mock<IUser>();
        var userId = Guid.NewGuid();
        var userProfile = new UserDto.UserGetRes()
        {
            Id = userId,
            Name = "Name",
            LastName = "LastName",
            Username = "username",
            MobileNo = "09121111111",
            UserRole = UserRole.SystemAdministrator,
            Active = true
        };
        mockUserService.Setup(x => x.GetProfileAsync(userId))
            .ReturnsAsync(new OperationResult<UserDto.UserGetRes?>("GetProfile")
                .Succeed("اطلاعات پروفایل با موفقیت یافت شد", HttpStatusCode.OK, userProfile));
        var userService = mockUserService.Object;
        var getProfileResult = await userService.GetProfileAsync(userId);
        Assert.NotNull(getProfileResult);
        Assert.True(getProfileResult.Success);
        Assert.NotNull(getProfileResult.Object);
        Assert.Equal(userId, getProfileResult.Object.Id);
        Assert.Equal("Name", getProfileResult.Object.Name);
    }
}