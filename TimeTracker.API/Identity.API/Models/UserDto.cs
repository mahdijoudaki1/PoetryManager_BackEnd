using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models
{

    public class SignUpDto : BaseDto<SignUpDto, User, int>
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public int LanguageId { get; set; }
        public int? CountryId { get; set; }

        public string LastName { get; set; }
        public string Gender { get; set; }
    }
    public class MyUserDto : BaseDto<MyUserDto, User, int>
    {
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public int LanguageId { get; set; }
        public int? CountryId { get; set; }

        public string LastName { get; set; }
        public string Gender { get; set; }
    }
    public class ChangeProfileDto
    {
        public string FirstName { get; set; }
        public int LanguageId { get; set; }
        public int? CountryId { get; set; }

        public string LastName { get; set; }
        public string Gender { get; set; }
    }

    public class SendPasswordResetEmailDto
    {
        public string UserName { get; set; }
    }

    public class ResetPasswordDto
    {
        public string UserName { get; set; }
        public string Otp { get; set; }
        public string NewPassword { get; set; }
    }

    public class ChangePasswordDto
    {
        public string NewPassword { get; set; }
        public string CurrentPassword { get; set; }
    }

    public class UserSearchModel
    {
        public Pagination? Pagination { get; set; }
        public int? Id { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public int LanguageId { get; set; }
        public int? CountryId { get; set; }

        public string LastName { get; set; }
        public string Gender { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsConfirmed { get; set; }
    }
    public class UserFilterResultDto : BaseDto<UserFilterResultDto, User, int>
    {
        public bool IsActive { get; set; }
        public bool IsConfirmed { get; set; }
        public string FirstName { get; set; }
        public int LanguageId { get; set; }
        public string CountryTitle { get; set; }
        public string LanguageTitle { get; set; }
        public string LanguageSymbol { get; set; }
        public string LanguageFormat { get; set; }
        public int? CountryId { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string UserName { get; set; }
    }
}
