using AutoMapper;
using AutoMapper.Internal;
using AutoMapper.QueryableExtensions;
using Common;
using Common.IdentityHelper;
using Common.Utilities;
using Data.Repositories;
using Entities;
using Entities.Gvex;
using Google.Apis.Calendar.v3.Data;
using GVEX.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Services;
using Services.SaveImage;
using Services.SendCalender;
using Services.SendEmail;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WebFramework.Api;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace GVEX.API.Controllers.v1.Register
{
    [ApiVersion("1")]
    public class RegisterController : BaseController
    {
        private readonly IRepository<Entities.User> _repository;
        private readonly IRepository<ConfirmEmail> _RepositoryConfirmEmail;
        private readonly IRepository<EmailSetting> _EmailSettinRepository;
        private readonly IUserClaimRepository _userClaimRepository;
        private readonly IMapper _mapper;
        private readonly IUserService _jwtService;
        private readonly UserManager<Entities.User> _userManager;
        private readonly ISaveImage _SaveImageService;
        private readonly IMailService _mailService;
        private readonly SiteSettings _siteSetting;
        private readonly IConfiguration _configuration;

        public RegisterController(IOptionsSnapshot<SiteSettings> settings,
            IMailService mailService,
            ISaveImage SaveImageService,
            IUserClaimRepository UserClaimRepository,
            IRepository<EmailSetting> EmailSettinRepository,
            IRepository<ConfirmEmail> RepositoryConfirmEmail,
            IUserService jwtService, UserManager<Entities.User> userManager,
            IRepository<Entities.User> repository,
            IMapper mapper, IConfiguration configuration, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _jwtService = jwtService;
            _userManager = userManager;
            _repository = repository;
            _mapper = mapper;
            _RepositoryConfirmEmail = RepositoryConfirmEmail;
            _EmailSettinRepository = EmailSettinRepository;
            _configuration = configuration;
            _mailService = mailService;
            _SaveImageService = SaveImageService;
            _siteSetting = settings.Value;
            _userClaimRepository = UserClaimRepository;
        }


        [AllowAnonymous]
        [HttpPost("SignUp")]
        public async Task<ApiResult> SignUp(SignUpDto dto, CancellationToken cancellationToken)
        {
            try
            {
                try
                {
                    var addr = new MailAddress(dto.UserName);
                    if (addr.Address != dto.UserName)
                        return BadRequest("Email format is invalid.");
                }
                catch
                {
                    return BadRequest("The provided email address is not in a valid format.");
                }

                var existsUserName = await _repository.Table.Where(p => p.UserName == dto.UserName).FirstOrDefaultAsync(cancellationToken);
                if (existsUserName != null)
                {
                    if (!existsUserName.IsConfirmed)
                    {
                        string code = await _userManager.GeneratePasswordResetTokenAsync(existsUserName);
                        _userManager.ResetPasswordAsync(existsUserName, code, dto.Password).GetAwaiter().GetResult();
                    }
                    return BadRequest("The entered username has already been used.");
                }

                User model = new User();
                model.UserName = dto.UserName;
                model.FirstName = dto.FirstName;
                model.LastName = dto.LastName;
                model.CountryId = dto.CountryId;
                model.LanguageId = dto.LanguageId;
                model.Gender = dto.Gender;
                model.IsConfirmed = false;

                var a = _userManager.CreateAsync(model, dto.Password).GetAwaiter().GetResult();
                if (!a.Succeeded)
                {
                    return BadRequest(a.Errors.First().Description);
                }

                var resultDto = await _repository.TableNoTracking.SingleOrDefaultAsync(p => p.UserName == model.UserName, cancellationToken);

                if (resultDto == null)
                {
                    return BadRequest("Internal Server Error");
                }


                ConfirmEmail confirm = new ConfirmEmail();
                confirm.UserId = resultDto.Id;
                confirm.Code = new Random().Next(111111, 999999);
                confirm.TypeConfirm = "Confirm";
                await _RepositoryConfirmEmail.AddAsync(confirm, cancellationToken);

                MailRequest mailRequest = new MailRequest();
                mailRequest.ToEmail = dto.UserName;
                mailRequest.Subject = "Otp Code Azharlessan";
                mailRequest.Body = "your OTP Code :" + confirm.Code.ToString();
                var configEmail = await _EmailSettinRepository.TableNoTracking.FirstOrDefaultAsync(cancellationToken);
                try
                {
                    await _mailService.SendEmailAsync(mailRequest, configEmail);
                }
                catch (Exception)
                {
                    return BadRequest("104;Cannot Send Email");

                }
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost("ReSendConfirm")]
        public async Task<ApiResult> ReSendConfirm(CancellationToken cancellationToken)
        {
            try
            {
                var exists = await _repository.GetByIdAsync(cancellationToken, userId);
                if (exists == null)
                    return BadRequest("User Not Found");

                var chaekDate = await _RepositoryConfirmEmail.TableNoTracking.Where(e => e.UserId == userId).OrderByDescending(e => e.Date).FirstOrDefaultAsync();
                var timeDifference = DateTime.UtcNow - chaekDate.Date;
                if (timeDifference.TotalMinutes < 1)
                {
                    var secondsRemaining = 180 - timeDifference.TotalSeconds;
                    return BadRequest($"OTP will be sent in {Math.Ceiling(secondsRemaining)} seconds.");
                }


                ConfirmEmail confirm = new ConfirmEmail();
                confirm.UserId = userId;
                confirm.Code = new Random().Next(111111, 999999);
                confirm.TypeConfirm = "Confirm";
                await _RepositoryConfirmEmail.AddAsync(confirm, cancellationToken);

                MailRequest mailRequest = new MailRequest();
                mailRequest.ToEmail = exists.UserName;
                mailRequest.Subject = "twst send email";
                mailRequest.Body = "your OTP Code : " + confirm.Code.ToString();
                var configEmail = await _EmailSettinRepository.TableNoTracking.FirstOrDefaultAsync(cancellationToken);

                await _mailService.SendEmailAsync(mailRequest, configEmail);

                //send Email

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost("CheckConfirm/{code:int}")]
        public async Task<ApiResult> CheckConfirm(int code, CancellationToken cancellationToken)
        {
            try
            {
                var exists = await _repository.GetByIdAsync(cancellationToken, userId);
                if (exists == null)
                    return BadRequest("User Not Found");
                var a = DateTime.UtcNow.AddMinutes(-1);
                var check = await _RepositoryConfirmEmail.TableNoTracking.Where(e => e.UserId == userId && e.Date > a && e.TypeConfirm == "Confirm").FirstOrDefaultAsync(cancellationToken);
                if (check == null)
                {
                    return BadRequest("Incorrect Code");
                }
                else
                {
                    if (check.Code != code)
                    {
                        return BadRequest("Incorrect Code");
                    }
                }
                exists.IsConfirmed = true;
                await _repository.UpdateAsync(exists, cancellationToken);
                await _userClaimRepository.AddAsync(
                    new UserClaim
                    {
                        UserId = userId,
                        ClaimType = ClaimStore.UserAccess,
                        ClaimValue = "User"
                    }, cancellationToken, true);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpPost("ChangeProfile")]
        public async Task<ApiResult> ChangeProfile(ChangeProfileDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _repository.GetByIdAsync(cancellationToken, userId);
                if (user == null)
                    return BadRequest("User Not Found");

                user.FirstName = dto.FirstName;
                user.LastName = dto.LastName;
                user.Gender = dto.Gender;
                user.CountryId = dto.CountryId;
                user.LanguageId = dto.LanguageId;
                await _repository.UpdateAsync(user, cancellationToken);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost("ChangePassword")]
        public async Task<ApiResult> ChangePassword(ChangePasswordDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _repository.GetByIdAsync(cancellationToken, userId);
                if (user == null)
                    return BadRequest("User Not Found");
                var checkPass = await _userManager.CheckPasswordAsync(user, dto.CurrentPassword);
                if (!checkPass)
                {
                    return BadRequest("The previous password is wrong");
                }
                var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
                if (result.Succeeded)
                {
                    return Ok();
                }
                else
                {
                    return BadRequest("Internal Server Error");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("forgotPassword")]
        public async Task<ApiResult> forgotPassword(SendPasswordResetEmailDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _repository.TableNoTracking.Where(p => p.UserName == dto.UserName).FirstOrDefaultAsync(cancellationToken);
                if (user == null)
                    return BadRequest("UserName not found.");
                if (user.DateResetPass >= DateTime.UtcNow.AddMinutes(-3))
                {
                    return BadRequest("Recently used this service.");
                }
                user.DateResetPass = DateTime.UtcNow;
                User checkCode;
                string Otp;
                do
                {
                    Random random = new Random();
                    const string chars = "0123456789";
                    Otp = new string(Enumerable.Repeat(chars, 6).Select(s => s[random.Next(s.Length)]).ToArray());
                    checkCode = await _repository.TableNoTracking.Where(e => e.OTPForgetPass == Otp).FirstOrDefaultAsync(cancellationToken);
                } while (checkCode != null);
                user.OTPForgetPass = Otp;

                await _repository.UpdateAsync(user, cancellationToken);
                MailRequest mailRequest = new MailRequest();
                mailRequest.ToEmail = dto.UserName;
                mailRequest.Subject = "twst send email";
                mailRequest.Body = "OTP : " + Otp;
                var configEmail = await _EmailSettinRepository.TableNoTracking.FirstOrDefaultAsync(cancellationToken);

                await _mailService.SendEmailAsync(mailRequest, configEmail);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("ResetPassword")]
        public async Task<ApiResult> ResetPassword(ResetPasswordDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _repository.TableNoTracking.Where(e => e.UserName == dto.UserName).FirstOrDefaultAsync(cancellationToken);
                if (user == null)
                    return BadRequest("user name not found.");
                if (user.OTPForgetPass != dto.Otp)
                    return BadRequest("OTP not Valid.");
                if (user.DateResetPass < DateTime.UtcNow.AddMinutes(-3))
                    return BadRequest("OTP not Valid.");

                var userrr = await _userManager.FindByIdAsync(user.Id.ToString());
                var token = await _userManager.GeneratePasswordResetTokenAsync(userrr);

                var result = await _userManager.ResetPasswordAsync(userrr, token, dto.NewPassword);
                if (result.Succeeded)
                {
                    userrr.AccessFailedCount = 0;
                    userrr.LockoutEnabled = true;
                    await _repository.UpdateAsync(userrr, cancellationToken);
                    return Ok();
                }
                else
                {
                    return BadRequest(result.Errors.FirstOrDefault().Code + " --- " + result.Errors.FirstOrDefault().Description);
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpGet("GetMyUserByToken")]
        public async Task<ApiResult<MyUserDto>> GetMyUserByToken(CancellationToken cancellationToken)
        {
            MyUserDto users = await _repository.TableNoTracking.ProjectTo<MyUserDto>(_mapper.ConfigurationProvider)
                .Where(w => w.Id == userId).FirstOrDefaultAsync(cancellationToken);

            return Ok(users);
        }

        #region [ Token ]
        /// <summary>
        /// This method generate JWT Token
        /// </summary>
        /// <param name="tokenRequest">The information of token request</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult> Token(/*[FromForm]*/ TokenRequest tokenRequest, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByNameAsync(tokenRequest.username);
            if (user == null)
                return BadRequest("Invalid username or password"); //Http status code 200 "isSuccess": false
                                                                   // throw new BadRequestException("نام کاربری یا رمز عبور اشتباه است"); //Http status code 400
            if (await _userManager.CheckPasswordAsync(user, tokenRequest.password))
            {
                if (user.LockoutEnabled)
                {
                    if (!user.IsActive)
                    {
                        return BadRequest("User Has DeActive");
                    }
                    user.AccessFailedCount = 0;
                    await _repository.UpdateAsync(user, cancellationToken);
                }
                else
                {
                    return BadRequest("User Has Locekd");
                }

            }
            else
            {
                if (user.LockoutEnabled)
                {
                    user.AccessFailedCount++;
                    if (user.AccessFailedCount > 10)
                    {
                        user.LockoutEnabled = false;
                    }
                    await _repository.UpdateAsync(user, cancellationToken);
                    return BadRequest("Invalid username or password");
                }
                else
                {
                    return BadRequest("User Has Locekd");
                }
            }


            var refreshToken = GenerateRefreshToken();
            _ = int.TryParse(_configuration["JWT:RefreshTokenValidityInDays"], out int refreshTokenValidityInDays);
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(100);
            user.ExpToken = DateTime.UtcNow.AddMinutes(_siteSetting.JwtSettings.ExpirationMinutes);

            var jwt = await _jwtService.GenerateAsync(user, refreshToken);

            await _userManager.UpdateAsync(user);
            return new JsonResult(jwt);

        }


        [AllowAnonymous]
        [HttpPost]
        [Route("refresh-token")]
        public async Task<ActionResult> RefreshToken(TokenModel tokenModel)
        {
            if (tokenModel is null)
            {
                return BadRequest("Invalid client request");
            }

            string accessToken = tokenModel.AccessToken;
            string refreshToken = tokenModel.RefreshToken;

            var principal = GetPrincipalFromExpiredToken(accessToken);
            if (principal == null)
            {
                return BadRequest("Invalid access token or refresh token");
            }

#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            string username = principal.Identity.Name;
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            var user = await _userManager.FindByNameAsync(username);

            if (user == null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return BadRequest("Invalid access token or refresh token");
            }

            var newAccessToken = CreateToken(principal.Claims.ToList());
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            await _userManager.UpdateAsync(user);

            return new ObjectResult(new
            {
                accessToken = new JwtSecurityTokenHandler().WriteToken(newAccessToken),
                refreshToken = newRefreshToken
            });
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("revoke/{username}")]
        public async Task<ActionResult> Revoke(string username)
        {
            var user = await _userManager.FindByNameAsync(username);
            if (user == null) return BadRequest("Invalid user name");

            user.RefreshToken = null;
            await _userManager.UpdateAsync(user);

            return NoContent();
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("revoke-all")]
        public async Task<IActionResult> RevokeAll()
        {
            var users = _userManager.Users.ToList();
            foreach (var user in users)
            {
                user.RefreshToken = null;
                await _userManager.UpdateAsync(user);
            }

            return NoContent();
        }

        #region [ Private ]
        private JwtSecurityToken CreateToken(List<Claim> authClaims)
        {
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]));
            _ = int.TryParse(_configuration["JWT:TokenValidityInMinutes"], out int tokenValidityInMinutes);

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                expires: DateTime.UtcNow.AddMinutes(tokenValidityInMinutes),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                );

            return token;
        }

        private static string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"])),
                ValidateLifetime = false
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);
            if (securityToken is not JwtSecurityToken jwtSecurityToken || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                throw new SecurityTokenException("Invalid token");

            return principal;

        }


        #endregion  [ Private ]

        #endregion [ Token ]

    }
}
