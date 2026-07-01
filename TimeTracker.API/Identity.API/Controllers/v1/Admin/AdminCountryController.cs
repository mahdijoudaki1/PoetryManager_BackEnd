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
    public class AdminCountryController : BaseController
    {
        private readonly IRepository<Country> _CountryRepository;
        private readonly IMapper _mapper;

        public AdminCountryController(
        IRepository<Country> CountryRepository,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _CountryRepository = CountryRepository;
            _mapper = mapper;
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(CountryDto dto, CancellationToken cancellationToken)
        {
            try
            {
                Country model = new Country();
                model.Symbol = dto.Symbol;
                model.Title = dto.Title;
                await _CountryRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update(CountryDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _CountryRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("Country not found.");

                model.Symbol = dto.Symbol;
                model.Title = dto.Title;
                await _CountryRepository.UpdateAsync(model, cancellationToken);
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
                var exist = await _CountryRepository.GetByIdAsync(cancellationToken, id);
                if (exist == null)
                    return BadRequest("Country not found.");

                exist.IsDeleted = true;
                await _CountryRepository.UpdateAsync(exist, cancellationToken);
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<CountryDto>>> Filter(CountrySearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<CountryDto> Res = new ResPagination<CountryDto>();

                var query = _CountryRepository.TableNoTracking.ProjectTo<CountryDto>(_mapper.ConfigurationProvider)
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
