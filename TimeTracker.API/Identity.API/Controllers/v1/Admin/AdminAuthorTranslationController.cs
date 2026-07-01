using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Repositories;
using Entities;
using GVEX.API.Models;
using GVEX.API.Models.Admin;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services;
using Services.SaveImage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebFramework.Api;

namespace GVEX.API.Controllers.v1.Admin
{
    [ApiVersion("1")]
    public class AdminAuthorTranslationController : BaseController
    {
        private readonly IRepository<AuthorTranslation> _AuthorTranslationRepository;
        private readonly IRepository<Author> _AuthorRepository;
        private readonly IRepository<Language> _LanguageRepository;
        private readonly IMapper _mapper;

        public AdminAuthorTranslationController(
        IRepository<AuthorTranslation> AuthorTranslationRepository,
        IMapper mapper,
        IRepository<Language> LanguageRepository,
        IRepository<Author> AuthorRepository,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _AuthorTranslationRepository = AuthorTranslationRepository;
            _LanguageRepository = LanguageRepository;
            _AuthorRepository = AuthorRepository;
            _mapper = mapper;
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(AuthorTranslationDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var exist = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (exist == null)
                    return BadRequest("Language not found.");

                var existAuthor = await _AuthorRepository.GetByIdAsync(cancellationToken, dto.AuthorId);
                if (existAuthor == null)
                    return BadRequest("Author not found.");

                AuthorTranslation model = new AuthorTranslation();
                model.FullName = dto.FullName;
                model.Biography = dto.Biography;
                model.LanguageId = dto.LanguageId;
                model.AuthorId = dto.AuthorId;

                await _AuthorTranslationRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update(AuthorTranslationDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _AuthorTranslationRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("AuthorTranslation not found.");

                var exist = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (exist == null)
                    return BadRequest("Language not found.");

                var existAuthor = await _AuthorRepository.GetByIdAsync(cancellationToken, dto.AuthorId);
                if (existAuthor == null)
                    return BadRequest("Author not found.");


                model.FullName = dto.FullName;
                model.Biography = dto.Biography;
                model.LanguageId = dto.LanguageId;
                model.AuthorId = dto.AuthorId;

                await _AuthorTranslationRepository.UpdateAsync(model, cancellationToken);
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
                var exist = await _AuthorTranslationRepository.GetByIdAsync(cancellationToken, id);
                if (exist == null)
                    return BadRequest("AuthorTranslation not found.");

                exist.IsDeleted = true;
                await _AuthorTranslationRepository.UpdateAsync(exist, cancellationToken);
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<AuthorTranslationFilterDto>>> Filter(AuthorTranslationSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<AuthorTranslationFilterDto> Res = new ResPagination<AuthorTranslationFilterDto>();

                var query = _AuthorTranslationRepository.TableNoTracking.ProjectTo<AuthorTranslationFilterDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (searchModel.LanguageId == null || searchModel.LanguageId == 0 || w.LanguageId == searchModel.LanguageId)
                        && (searchModel.AuthorId == null || searchModel.AuthorId == 0 || w.AuthorId == searchModel.AuthorId)
                        && (string.IsNullOrWhiteSpace(searchModel.FullName) || w.FullName.Contains(searchModel.FullName))
                        && (string.IsNullOrWhiteSpace(searchModel.Biography) || w.Biography.Contains(searchModel.Biography))
                    );

                var resultCount = await query.CountAsync(cancellationToken);

                if (searchModel.Pagination != null && searchModel.Pagination.PageNumber > 0 && searchModel.Pagination.PageSize > 0)
                {
                    query = query.Skip((searchModel.Pagination.PageNumber - 1) * searchModel.Pagination.PageSize).Take(searchModel.Pagination.PageSize);
                }

                var lstRes = await query.ToListAsync(cancellationToken);

                Res.Data = lstRes;
                Res.ResultCount = resultCount;
                return Ok(Res);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }
    }
}
