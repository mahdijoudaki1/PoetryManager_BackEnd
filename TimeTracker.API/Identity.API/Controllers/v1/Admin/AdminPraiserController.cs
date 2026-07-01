using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Repositories;
using Entities;
using GVEX.API.Models;
using GVEX.API.Models.Admin;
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
    public class AdminPraiserController : BaseController
    {
        private readonly IRepository<Praiser> _PraiserRepository;
        private readonly IRepository<Language> _LanguageRepository;
        private readonly IRepository<Poem> _PoemPoemRepository;
        private readonly IRepository<Country> _CountryRepository;
        private readonly IRepository<City> _CityRepository;
        private readonly IMapper _mapper;
        private readonly ISaveImage _SaveImage;

        public AdminPraiserController(
            IRepository<Praiser> PraiserRepository,
            IRepository<Language> LanguageRepository,
            IRepository<Poem> PoemPoemRepository,
            ISaveImage SaveImage,
            IMapper mapper,
            IRepository<Country> CountryRepository,
            IRepository<City> CityRepository,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _PraiserRepository = PraiserRepository;
            _LanguageRepository = LanguageRepository;
            _PoemPoemRepository = PoemPoemRepository;
            _CountryRepository = CountryRepository;
            _CityRepository = CityRepository;
            _mapper = mapper;
            _SaveImage = SaveImage;
        }
        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create([FromForm] PraiserCrDto dto, CancellationToken cancellationToken)
        {
            try
            {
                if (dto.CountryId != null)
                {

                    var exist = await _CountryRepository.GetByIdAsync(cancellationToken, dto.CountryId);
                    if (exist == null)
                        return BadRequest("Country not found.");
                }
                if (dto.CityId != null)
                {

                    var existCity = await _CityRepository.GetByIdAsync(cancellationToken, dto.CityId);
                    if (existCity == null)
                        return BadRequest("City not found.");
                }
                Praiser model = new Praiser();
                model.BirthDate = dto.BirthDate;
                model.DeathDate = dto.DeathDate;
                model.FullName = dto.FullName;
                model.Biography = dto.Biography;
                model.CityId = dto.CityId;
                model.CountryId = dto.CountryId;

                if (dto.Image != null && dto.Image.Length > 0)
                {
                    var profilePicturePath = await _SaveImage.SavePictureAsync(dto.Image);
                    if (profilePicturePath.Status)
                    {
                        model.LinkImage = profilePicturePath.Link;
                    }
                }


                await _PraiserRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update([FromForm] PraiserCrDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _PraiserRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("Praiser not found.");
                if (dto.CountryId != null)
                {

                    var exist = await _CountryRepository.GetByIdAsync(cancellationToken, dto.CountryId);
                    if (exist == null)
                        return BadRequest("Country not found.");
                }
                if (dto.CityId != null)
                {

                    var existCity = await _CityRepository.GetByIdAsync(cancellationToken, dto.CityId);
                    if (existCity == null)
                        return BadRequest("City not found.");
                }

                model.BirthDate = dto.BirthDate;
                model.DeathDate = dto.DeathDate;
                model.FullName = dto.FullName;
                model.Biography = dto.Biography;
                model.CityId = dto.CityId;
                model.CountryId = dto.CountryId;

                if (dto.Image != null && dto.Image.Length > 0)
                {
                    var profilePicturePath = await _SaveImage.SavePictureAsync(dto.Image);
                    if (profilePicturePath.Status)
                    {
                        model.LinkImage = profilePicturePath.Link;
                    }
                }


                await _PraiserRepository.UpdateAsync(model, cancellationToken);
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
                var Praiser = await _PraiserRepository.GetByIdAsync(cancellationToken, id);
                if (Praiser == null)
                    return BadRequest("Praiser not found.");

                Praiser.IsDeleted = true;
                await _PraiserRepository.UpdateAsync(Praiser, cancellationToken);

                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<PraiserFilterDto>>> Filter(PraiserSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<PraiserFilterDto> Res = new ResPagination<PraiserFilterDto>();
                var CountLan = await _LanguageRepository.TableNoTracking.CountAsync(cancellationToken) - 1;
                var query = _PraiserRepository.TableNoTracking
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (searchModel.CountryId == null || searchModel.CountryId == 0 || w.CountryId == searchModel.CountryId)
                        && (searchModel.CityId == null || searchModel.CityId == 0 || w.CityId == searchModel.CityId)
                        && (string.IsNullOrWhiteSpace(searchModel.FullName) || w.FullName.Contains(searchModel.FullName))
                        && (string.IsNullOrWhiteSpace(searchModel.Biography) || w.Biography.Contains(searchModel.Biography))
                        && (searchModel.IsAllTrans == null || ((w.PraiserTranslations.Count() == CountLan) == searchModel.IsAllTrans))
                    ).ProjectTo<PraiserFilterDto>(_mapper.ConfigurationProvider);

                // تعداد کل نتایج بدون در نظر گرفتن صفحه بندی
                var resultCount = await query.CountAsync(cancellationToken);

                // اگر Pagination معتبر بود، اعمال شود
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
