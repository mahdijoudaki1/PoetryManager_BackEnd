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
    public class AdminLanguageController : BaseController
    {
        private readonly IRepository<Language> _LanguageRepository;
        private readonly IMapper _mapper;

        public AdminLanguageController(
        IRepository<Language> LanguageRepository,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _LanguageRepository = LanguageRepository;
            _mapper = mapper;
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(LanguageDto dto, CancellationToken cancellationToken)
        {
            try
            {
                Language model = new Language();
                model.Symbol = dto.Symbol;
                model.Title = dto.Title;
                model.Format = dto.Format;
                model.IsInterface = dto.IsInterface;
                await _LanguageRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update(LanguageDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("Language not found.");

                model.Symbol = dto.Symbol;
                model.Title = dto.Title;
                model.Format = dto.Format;
                model.IsInterface = dto.IsInterface;
                await _LanguageRepository.UpdateAsync(model, cancellationToken);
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
                var exist = await _LanguageRepository.GetByIdAsync(cancellationToken, id);
                if (exist == null)
                    return BadRequest("Language not found.");

                exist.IsDeleted = true;
                await _LanguageRepository.UpdateAsync(exist, cancellationToken);
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<LanguageDto>>> Filter(LanguageSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<LanguageDto> Res = new ResPagination<LanguageDto>();

                var query = _LanguageRepository.TableNoTracking.ProjectTo<LanguageDto>(_mapper.ConfigurationProvider)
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
