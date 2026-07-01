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
    public class AdminCategoryTranslationController : BaseController
    {
        private readonly IRepository<CategoryTranslation> _CategoryTranslationRepository;
        private readonly IRepository<CategoryTitle> _CategoryRepository;
        private readonly IRepository<Language> _LanguageRepository;
        private readonly IMapper _mapper;

        public AdminCategoryTranslationController(
        IRepository<CategoryTranslation> CategoryTranslationRepository,
        IMapper mapper,
        IRepository<Language> LanguageRepository,
        IRepository<CategoryTitle> CategoryRepository,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _CategoryTranslationRepository = CategoryTranslationRepository;
            _LanguageRepository = LanguageRepository;
            _CategoryRepository = CategoryRepository;
            _mapper = mapper;
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(CategoryTranslationDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var exist = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (exist == null)
                    return BadRequest("Language not found.");

                var existCategory = await _CategoryRepository.GetByIdAsync(cancellationToken, dto.CategoryTitleId);
                if (existCategory == null)
                    return BadRequest("Category not found.");

                CategoryTranslation model = new CategoryTranslation();
                model.Symbol = dto.Symbol;
                model.Title = dto.Title;
                model.LanguageId = dto.LanguageId;
                model.CategoryTitleId = dto.CategoryTitleId;

                await _CategoryTranslationRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update(CategoryTranslationDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _CategoryTranslationRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("CategoryTranslation not found.");

                var exist = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (exist == null)
                    return BadRequest("Language not found.");

                var existCategory = await _CategoryRepository.GetByIdAsync(cancellationToken, dto.CategoryTitleId);
                if (existCategory == null)
                    return BadRequest("Category not found.");


                model.Symbol = dto.Symbol;
                model.Title = dto.Title;
                model.LanguageId = dto.LanguageId;
                model.CategoryTitleId = dto.CategoryTitleId;

                await _CategoryTranslationRepository.UpdateAsync(model, cancellationToken);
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
                var exist = await _CategoryTranslationRepository.GetByIdAsync(cancellationToken, id);
                if (exist == null)
                    return BadRequest("CategoryTranslation not found.");

                exist.IsDeleted = true;
                await _CategoryTranslationRepository.UpdateAsync(exist, cancellationToken);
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
        public async Task<ApiResult<ResPagination<CategoryTranslationFilterDto>>> Filter(CategoryTranslationSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<CategoryTranslationFilterDto> Res = new ResPagination<CategoryTranslationFilterDto>();

                var query = _CategoryTranslationRepository.TableNoTracking.ProjectTo<CategoryTranslationFilterDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (searchModel.LanguageId == null || searchModel.LanguageId == 0 || w.LanguageId == searchModel.LanguageId)
                        && (searchModel.CategoryTitleId == null || searchModel.CategoryTitleId == 0 || w.CategoryTitleId == searchModel.CategoryTitleId)
                        && (string.IsNullOrWhiteSpace(searchModel.Title) || w.Title.Contains(searchModel.Title))
                        && (string.IsNullOrWhiteSpace(searchModel.Symbol) || w.Symbol.Contains(searchModel.Symbol))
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
