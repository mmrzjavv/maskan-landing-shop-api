using System.ComponentModel.DataAnnotations;
using Landing.Domain.Enums;

namespace Landing.Application.Features.Users.DTOs;
public static class UserDto
{
    public class UserCreateReq
    {
        [Required(ErrorMessage = "نام الزامی است")]
        [StringLength(150, ErrorMessage = "نام نمی‌تواند بیشتر از 150 کاراکتر باشد")]
        public string Name { get; init; } = string.Empty;
        [Required(ErrorMessage = "نام خانوادگی الزامی است")]
        [StringLength(200, ErrorMessage = "نام خانوادگی نمی‌تواند بیشتر از 200 کاراکتر باشد")]
        public string LastName { get; init; } = string.Empty;
        [Required(ErrorMessage = "شماره موبایل الزامی است")]
        [StringLength(13, ErrorMessage = "شماره موبایل نمی‌تواند بیشتر از 13 کاراکتر باشد")]
        public string MobileNo { get; init; } = string.Empty;
        [Required(ErrorMessage = "نام کاربری الزامی است")]
        [StringLength(50, ErrorMessage = "نام کاربری نمی‌تواند بیشتر از 50 کاراکتر باشد")]
        public string Username { get; init; } = string.Empty;
        [Required(ErrorMessage = "رمز عبور الزامی است")]
        [MinLength(6, ErrorMessage = "رمز عبور باید حداقل 6 کاراکتر باشد")]
        public string Password { get; init; } = string.Empty;
        [Required(ErrorMessage = "نقش کاربر الزامی است")]
        public UserRole Role { get; init; }
    }
    public class UserUpdateReq
    {
        [Required(ErrorMessage = "نام الزامی است")]
        [StringLength(150, ErrorMessage = "نام نمی‌تواند بیشتر از 150 کاراکتر باشد")]
        public string Name { get; init; } = string.Empty;
        [Required(ErrorMessage = "نام خانوادگی الزامی است")]
        [StringLength(200, ErrorMessage = "نام خانوادگی نمی‌تواند بیشتر از 200 کاراکتر باشد")]
        public string LastName { get; init; } = string.Empty;
        [Required(ErrorMessage = "شماره موبایل الزامی است")]
        [StringLength(13, ErrorMessage = "شماره موبایل نمی‌تواند بیشتر از 13 کاراکتر باشد")]
        public string MobileNo { get; init; } = string.Empty;
        [Required(ErrorMessage = "نام کاربری الزامی است")]
        [StringLength(50, ErrorMessage = "نام کاربری نمی‌تواند بیشتر از 50 کاراکتر باشد")]
        public string Username { get; init; } = string.Empty;
        [Required(ErrorMessage = "نقش کاربر الزامی است")]
        public UserRole Role { get; init; }
        public bool Active { get; init; }
    }
    public class UserLoginReq
    {
        [Required(ErrorMessage = "نام کاربری الزامی است")]
        public string Username { get; init; } = string.Empty;
        [Required(ErrorMessage = "رمز عبور الزامی است")]
        public string Password { get; init; } = string.Empty;
    }
    public class LoginRes
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string MobileNo { get; init; } = string.Empty;
        public string Username { get; init; } = string.Empty;
        public bool Active { get; init; }
        public UserRole Role { get; init; }
        public string RoleDisplayName { get; init; } = string.Empty;
        public bool PasswordNeedUpgrade { get; init; }
    }
    public class UserGetRes
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string MobileNo { get; init; } = string.Empty;
        public string Username { get; init; } = string.Empty;
        public bool Active { get; init; }
        public UserRole UserRole { get; init; }
        public DateTime CreateDate { get; init; }
        public DateTime? ModifyDate { get; init; }
    }
    public class UserGetDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string Username { get; init; } = string.Empty;
        public UserRole Role { get; init; }
        public string RoleDisplayName { get; init; } = string.Empty;
    }
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "شناسه کاربر الزامی است")]
        public Guid UserId { get; init; }
        [Required(ErrorMessage = "رمز عبور جدید الزامی است")]
        [MinLength(6, ErrorMessage = "رمز عبور باید حداقل 6 کاراکتر باشد")]
        public string NewPassword { get; init; } = string.Empty;
    }
    public class UserSearchDto
    {
        public string? SearchTerm { get; init; }
        public UserRole? Role { get; init; }
        public bool? Active { get; init; }
    }
}