using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Repositories;
using Entities;
using GVEX.API.Models;
using GVEX.API.Models.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Tls;
using Services;
using Services.SaveImage;
using Services.SendEmail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebFramework.Api;

namespace GVEX.API.Controllers.v1.Admin
{
    [ApiVersion("1")]
    public class AdminCategoryController : BaseController
    {
        private readonly IRepository<CategoryTitle> _CategoryRepository;
        private readonly IRepository<CategoryTree> _CategoryTreeRepository;
        private readonly IMapper _mapper;

        public AdminCategoryController(
        IRepository<CategoryTitle> CategoryRepository,
        IRepository<CategoryTree> CategoryTreeRepository,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _CategoryRepository = CategoryRepository;
            _CategoryTreeRepository = CategoryTreeRepository;
            _mapper = mapper;
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(CategoryDto dto, CancellationToken cancellationToken)
        {
            try
            {
                CategoryTitle model = new CategoryTitle();
                model.Symbol = dto.Symbol;
                model.Title = dto.Title;
                await _CategoryRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update(CategoryDto dto, CancellationToken cancellationToken)
        {
            try
            {

                var model = await _CategoryRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("Category not found.");

                model.Symbol = dto.Symbol;
                model.Title = dto.Title;
                await _CategoryRepository.UpdateAsync(model, cancellationToken);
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

                var exist = await _CategoryRepository.GetByIdAsync(cancellationToken, id);
                if (exist == null)
                    return BadRequest("Category not found.");

                exist.IsDeleted = true;
                await _CategoryRepository.UpdateAsync(exist, cancellationToken);

                var removeItems = await _CategoryTreeRepository.TableNoTracking.Where(w => w.CategoryTitleId == id).ToListAsync(cancellationToken);
                if (removeItems.Count > 0)
                    return BadRequest("Cannt delete category");

                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<CategoryFilterDto>>> Filter(CategorySearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<CategoryFilterDto> Res = new ResPagination<CategoryFilterDto>();

                var query = _CategoryRepository.TableNoTracking.ProjectTo<CategoryFilterDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (string.IsNullOrWhiteSpace(searchModel.Symbol) || w.Symbol.Contains(searchModel.Symbol))
                        && (string.IsNullOrWhiteSpace(searchModel.Title) || w.Title.Contains(searchModel.Title))
                    );

                var resultCount = await query.CountAsync(cancellationToken);

                if (searchModel.Pagination != null
                    && searchModel.Pagination.PageNumber > 0
                    && searchModel.Pagination.PageSize > 0)
                {
                    query = query.Skip((searchModel.Pagination.PageNumber - 1) * searchModel.Pagination.PageSize)
                                 .Take(searchModel.Pagination.PageSize);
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
