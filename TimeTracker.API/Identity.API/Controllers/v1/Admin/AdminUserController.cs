using AutoMapper;
using AutoMapper.QueryableExtensions;
using Common.IdentityHelper;
using Data.Repositories;
using Entities;
using GVEX.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services;
using Services.SaveImage;
using Services.SendEmail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using WebFramework.Api;

namespace GVEX.API.Controllers.v1.Admin
{
    [ApiVersion("1")]
    public class AdminUserController : BaseController
    {
        private readonly IRepository<User> _repository;
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        private readonly UserManager<User> _userManager;
        private readonly IUserClaimRepository _userClaimRepository;

        public AdminUserController(
            IUserRepository userRepository,
            UserManager<User> userManager,
            IRepository<User> repository,
            IUserClaimRepository UserClaimRepository,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)

        {
            _userRepository = userRepository;
            _userManager = userManager;
            _repository = repository;
            _mapper = mapper;
            _userClaimRepository = UserClaimRepository;
        }


        [AllowAnonymous]
        //[ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("CreateAdmin")]
        public async Task<ApiResult> CreateAdmin(SignUpDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var existsUser = await _userRepository.TableNoTracking.AnyAsync(p => p.UserName == dto.UserName);
                if (existsUser)
                    return BadRequest("Duplicate username.");

                User model = new User();
                model.IsConfirmed = true;
                model.FirstName = dto.FirstName;
                model.LastName = dto.LastName;
                model.Gender = dto.Gender;
                model.UserName = dto.UserName;
                model.CountryId = dto.CountryId;
                model.LanguageId = dto.LanguageId;

                var check = _userManager.CreateAsync(model, dto.Password).GetAwaiter().GetResult();
                if (!check.Succeeded)
                {
                    return BadRequest(check.Errors.First().Description);
                }

                var resultDto = await _repository.TableNoTracking.SingleOrDefaultAsync(p => p.UserName == model.UserName, cancellationToken);

                if (resultDto == null)
                {
                    return BadRequest("Internal Server Error");
                }


                await _userClaimRepository.AddAsync(
                    new UserClaim
                    {
                        UserId = resultDto.Id,
                        ClaimType = ClaimStore.UserAccess,
                        ClaimValue = "Admin"
                    }, cancellationToken, true);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Update")]
        public async Task<ApiResult> Update(SignUpDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _repository.GetByIdAsync(cancellationToken, dto.Id);
                if (user == null)
                    return BadRequest("User Not Found");
                user.FirstName = dto.FirstName;
                user.LastName = dto.LastName;
                user.CountryId = dto.CountryId;
                user.LanguageId = dto.LanguageId;
                user.Gender = dto.Gender;

                if (dto.Password != null)
                {
                    string code = await _userManager.GeneratePasswordResetTokenAsync(user);

                    _userManager.ResetPasswordAsync(user, code, dto.Password).GetAwaiter().GetResult();
                }

                await _repository.UpdateAsync(user, cancellationToken);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }


        }


        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Delete/{id:int}")]
        public async Task<ApiResult> Delete(int id, CancellationToken cancellationToken)
        {
            try
            {
                var updateUser = await _userRepository.GetByIdAsync(cancellationToken, id);
                if (updateUser == null)
                    return BadRequest("User Not Found");

                updateUser.IsDeleted = true;
                await _userRepository.UpdateAsync(updateUser, cancellationToken);

                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("ChangeActive/{id:int}")]
        public async Task<ApiResult> ChangeActive(int id, CancellationToken cancellationToken)
        {
            try
            {
                var updateUser = await _userRepository.GetByIdAsync(cancellationToken, id);
                if (updateUser == null)
                    return BadRequest("User Not Found");
                updateUser.IsActive = !updateUser.IsActive;

                await _userRepository.UpdateAsync(updateUser, cancellationToken);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }


        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<UserFilterResultDto>>> Filter(UserSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<UserFilterResultDto> data = new ResPagination<UserFilterResultDto>();

                var query = _repository.TableNoTracking.ProjectTo<UserFilterResultDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        &&(searchModel.CountryId == null || searchModel.CountryId == 0 || w.CountryId == searchModel.CountryId)
                        &&(searchModel.LanguageId == null || searchModel.LanguageId == 0 || w.LanguageId == searchModel.LanguageId)
                        && (string.IsNullOrWhiteSpace(searchModel.UserName) || w.UserName.Contains(searchModel.UserName))
                        && (string.IsNullOrWhiteSpace(searchModel.FirstName) || w.FirstName.Contains(searchModel.FirstName))
                        && (string.IsNullOrWhiteSpace(searchModel.LastName) || w.LastName.Contains(searchModel.LastName))
                        && (string.IsNullOrWhiteSpace(searchModel.Gender) || w.Gender.Contains(searchModel.Gender))
                        && (searchModel.IsActive == null || w.IsActive == searchModel.IsActive)
                        && (searchModel.IsConfirmed == null || w.IsConfirmed == searchModel.IsConfirmed)
                    );

                var resultCount = await query.CountAsync(cancellationToken);

                if (searchModel.Pagination != null
                    && searchModel.Pagination.PageNumber > 0
                    && searchModel.Pagination.PageSize > 0)
                {
                    query = query.Skip((searchModel.Pagination.PageNumber - 1) * searchModel.Pagination.PageSize)
                                 .Take(searchModel.Pagination.PageSize);
                }

                var lstUsers = await query.ToListAsync(cancellationToken);

                data.Data = lstUsers;
                data.ResultCount = resultCount;

                return Ok(data);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }
    }
}
