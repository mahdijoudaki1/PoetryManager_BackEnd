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
    public class AdminCityController : BaseController
    {
        private readonly IRepository<City> _CityRepository;
        private readonly IRepository<Country> _CountryRepository;
        private readonly IMapper _mapper;

        public AdminCityController(
        IRepository<City> CityRepository,
        IMapper mapper,
        IRepository<Country> CountryRepository,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _CityRepository = CityRepository;
            _CountryRepository = CountryRepository;
            _mapper = mapper;
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(CityDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var exist = await _CountryRepository.GetByIdAsync(cancellationToken, dto.CountryId);
                if (exist == null)
                    return BadRequest("Country not found.");

                City model = new City();
                model.Symbol = dto.Symbol;
                model.Title = dto.Title;
                model.CountryId = dto.CountryId;
                await _CityRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update(CityDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var exist = await _CountryRepository.GetByIdAsync(cancellationToken, dto.CountryId);
                if (exist == null)
                    return BadRequest("Country not found.");

                var model = await _CityRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("City not found.");

                model.Symbol = dto.Symbol;
                model.Title = dto.Title;
                model.CountryId = dto.CountryId;
                await _CityRepository.UpdateAsync(model, cancellationToken);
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
                var exist = await _CityRepository.GetByIdAsync(cancellationToken, id);
                if (exist == null)
                    return BadRequest("City not found.");

                exist.IsDeleted = true;
                await _CityRepository.UpdateAsync(exist, cancellationToken);
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<CityFilterDto>>> Filter(CitySearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<CityFilterDto> Res = new ResPagination<CityFilterDto>();

                var query = _CityRepository.TableNoTracking.ProjectTo<CityFilterDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (searchModel.CountryId == null || searchModel.CountryId == 0 || w.CountryId == searchModel.CountryId)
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
