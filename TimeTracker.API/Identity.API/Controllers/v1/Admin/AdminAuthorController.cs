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
    public class AdminAuthorController : BaseController
    {
        private readonly IRepository<Author> _AuthorRepository;
        private readonly IRepository<Country> _CountryRepository;
        private readonly IRepository<City> _CityRepository;
        private readonly IRepository<AuthorTranslation> _AuthorTranslationRepository;
        private readonly IRepository<Poem> _PoemPoemRepository;
        private readonly IRepository<PoemTranslation> _PoemTranslationRepository;
        private readonly IRepository<PoemText> _PoemTextRepository;
        private readonly IRepository<PoemTextTranslation> _PoemTextTranslationRepository;
        private readonly IRepository<Language> _LanguageRepository;
        private readonly IMapper _mapper;
        private readonly ISaveImage _SaveImage;

        public AdminAuthorController(
            IRepository<Author> AuthorRepository,
            IRepository<Language> LanguageRepository,
            IRepository<AuthorTranslation> AuthorTranslationRepository,
            IRepository<Poem> PoemPoemRepository,
            IRepository<PoemTranslation> PoemTranslationRepository,
            IRepository<PoemText> PoemTextRepository,
            IRepository<PoemTextTranslation> PoemTextTranslationRepository,
            ISaveImage SaveImage,
            IMapper mapper,
            IRepository<Country> CountryRepository,
            IRepository<City> CityRepository,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _AuthorRepository = AuthorRepository;
            _LanguageRepository = LanguageRepository;
            _AuthorTranslationRepository = AuthorTranslationRepository;
            _PoemPoemRepository = PoemPoemRepository;
            _PoemTranslationRepository = PoemTranslationRepository;
            _PoemTextRepository = PoemTextRepository;
            _PoemTextTranslationRepository = PoemTextTranslationRepository;
            _CountryRepository = CountryRepository;
            _CityRepository = CityRepository;
            _mapper = mapper;
            _SaveImage = SaveImage;
        }
        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create([FromForm] AuthorCrDto dto, CancellationToken cancellationToken)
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
                Author model = new Author();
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


                await _AuthorRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update([FromForm] AuthorCrDto dto, CancellationToken cancellationToken)
        {
            try
            {

                var model = await _AuthorRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("Author not found.");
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


                await _AuthorRepository.UpdateAsync(model, cancellationToken);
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
                var author = await _AuthorRepository.GetByIdAsync(cancellationToken, id);
                if (author == null)
                    return BadRequest("Author not found.");

                // حذف نرم خود Author
                author.IsDeleted = true;
                await _AuthorRepository.UpdateAsync(author, cancellationToken);

                // حذف نرم AuthorTranslations
                var authorTranslations = await _AuthorTranslationRepository
                    .Table
                    .Where(x => x.AuthorId == id)
                    .ToListAsync(cancellationToken);
                foreach (var item in authorTranslations)
                {
                    item.IsDeleted = true;
                }
                await _AuthorTranslationRepository.UpdateRangeAsync(authorTranslations, cancellationToken);


                var poems = await _PoemPoemRepository
                    .Table
                    .Where(x => x.AuthorId == id)
                    .ToListAsync(cancellationToken);

                foreach (var poem in poems)
                {
                    poem.IsDeleted = true;
                    await _PoemPoemRepository.UpdateAsync(poem, cancellationToken);

                    // حذف نرم PoemTranslations
                    var poemTranslations = await _PoemTranslationRepository
                        .Table
                        .Where(x => x.PoemId == poem.Id)
                        .ToListAsync(cancellationToken);
                    foreach (var tr in poemTranslations)
                    {
                        tr.IsDeleted = true;
                    }
                    await _PoemTranslationRepository.UpdateRangeAsync(poemTranslations, cancellationToken);

                    // حذف نرم PoemTexts و وابستگی‌هاشون
                    var poemTexts = await _PoemTextRepository
                        .Table
                        .Where(x => x.PoemId == poem.Id)
                        .ToListAsync(cancellationToken);
                    foreach (var pt in poemTexts)
                    {
                        pt.IsDeleted = true;
                        await _PoemTextRepository.UpdateAsync(pt, cancellationToken);

                        // حذف نرم PoemTextTranslations
                        var ptTranslations = await _PoemTextTranslationRepository
                            .Table
                            .Where(x => x.PoemTextId == pt.Id)
                            .ToListAsync(cancellationToken);
                        foreach (var pttr in ptTranslations)
                        {
                            pttr.IsDeleted = true;
                        }
                        await _PoemTextTranslationRepository.UpdateRangeAsync(ptTranslations, cancellationToken);
                    }
                }
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [AllowAnonymous]
        //[ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<AuthorFilterDto>>> Filter(AuthorSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<AuthorFilterDto> Res = new ResPagination<AuthorFilterDto>();
                var CountLan = await _LanguageRepository.TableNoTracking.CountAsync(cancellationToken)-1;
                var query = _AuthorRepository.TableNoTracking
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (searchModel.CountryId == null || searchModel.CountryId == 0 || w.CountryId == searchModel.CountryId)
                        && (searchModel.CityId == null || searchModel.CityId == 0 || w.CityId == searchModel.CityId)
                        && (string.IsNullOrWhiteSpace(searchModel.FullName) || w.FullName.Contains(searchModel.FullName))
                        && (string.IsNullOrWhiteSpace(searchModel.Biography) || w.Biography.Contains(searchModel.Biography))
                        &&(searchModel.IsAllTrans == null||((w.AuthorTranslations.Count()== CountLan)== searchModel.IsAllTrans))
                    ).ProjectTo<AuthorFilterDto>(_mapper.ConfigurationProvider);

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
