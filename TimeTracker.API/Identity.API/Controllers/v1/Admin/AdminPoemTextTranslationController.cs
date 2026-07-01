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
    public class AdminPoemTextTranslationController : BaseController
    {
        private readonly IRepository<PoemTextTranslation> _PoemTextTranslationRepository;
        private readonly IRepository<PoemText> _PoemTextRepository;
        private readonly IRepository<Language> _LanguageRepository;
        private readonly IRepository<Poem> _PoemRepository;
        private readonly IMapper _mapper;

        public AdminPoemTextTranslationController(
        IRepository<PoemTextTranslation> PoemTextTranslationRepository,
        IMapper mapper,
        IRepository<Language> LanguageRepository,
        IRepository<PoemText> PoemTextRepository,
        IRepository<Poem> PoemRepository,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _PoemTextTranslationRepository = PoemTextTranslationRepository;
            _LanguageRepository = LanguageRepository;
            _PoemRepository = PoemRepository;
            _PoemTextRepository = PoemTextRepository;
            _mapper = mapper;
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(PoemTextsTranslationDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var existLanguage = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (existLanguage == null)
                    return BadRequest("Language not found.");

                var existPoem = await _PoemRepository.GetByIdAsync(cancellationToken, dto.PoemId);
                if (existPoem == null)
                    return BadRequest("Poem not found.");

                var checkw = await _PoemTextTranslationRepository.TableNoTracking.Where(w => w.LanguageId == dto.LanguageId && w.PoemText.PoemId == dto.PoemId).AnyAsync(cancellationToken);
                if (checkw)
                    return BadRequest("Poem already has Translation.");


                var poemTextIds = dto.PoemLines.Select(x => x.PoemTextId).ToList();
                var poemTexts = await _PoemTextRepository.TableNoTracking
                    .Where(x => poemTextIds.Contains(x.Id))
                    .ToListAsync(cancellationToken);

                if (poemTexts.Count != poemTextIds.Count || poemTexts.Any(x => x.PoemId != dto.PoemId))
                    return BadRequest("Invalid PoemText items provided.");

                List<PoemTextTranslation> lst = new List<PoemTextTranslation>();
                foreach (var item in dto.PoemLines)
                {
                    PoemTextTranslation model = new PoemTextTranslation();
                    model.PoemTextId = item.PoemTextId;
                    model.LanguageId = dto.LanguageId;
                    model.PoemLines = item.PoemLines;
                    lst.Add(model);
                }

                await _PoemTextTranslationRepository.AddRangeAsync(lst, cancellationToken);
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
        public async Task<ApiResult> Update(PoemTextsTranslationDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var existLanguage = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (existLanguage == null)
                    return BadRequest("Language not found.");

                var existPoem = await _PoemRepository.GetByIdAsync(cancellationToken, dto.PoemId);
                if (existPoem == null)
                    return BadRequest("Poem not found.");


                var poemTextIds = dto.PoemLines.Select(x => x.PoemTextId).ToList();
                var poemTexts = await _PoemTextRepository.TableNoTracking
                    .Where(x => poemTextIds.Contains(x.Id))
                    .ToListAsync(cancellationToken);

                if (poemTexts.Count != poemTextIds.Count || poemTexts.Any(x => x.PoemId != dto.PoemId))
                    return BadRequest("Invalid PoemText items provided.");


                var remove = await _PoemTextTranslationRepository.TableNoTracking.Where(w => w.LanguageId == dto.LanguageId && w.PoemText.PoemId == dto.PoemId).ToListAsync(cancellationToken);
                foreach (var item in remove)
                {
                    item.IsDeleted = true;
                }
                await _PoemTextTranslationRepository.UpdateRangeAsync(remove, cancellationToken);

                List<PoemTextTranslation> lst = new List<PoemTextTranslation>();
                foreach (var item in dto.PoemLines)
                {
                    PoemTextTranslation model = new PoemTextTranslation();
                    model.PoemTextId = item.PoemTextId;
                    model.LanguageId = dto.LanguageId;
                    model.PoemLines = item.PoemLines;
                    lst.Add(model);
                }

                await _PoemTextTranslationRepository.AddRangeAsync(lst, cancellationToken);
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }


        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Delete")]
        public async Task<ApiResult> Delete(PoemTextsTranslationDeleteDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var existLanguage = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (existLanguage == null)
                    return BadRequest("Language not found.");

                var existPoem = await _PoemRepository.GetByIdAsync(cancellationToken, dto.PoemId);
                if (existPoem == null)
                    return BadRequest("Poem not found.");

                var remove = await _PoemTextTranslationRepository.TableNoTracking.Where(w => w.LanguageId == dto.LanguageId && w.PoemText.PoemId == dto.PoemId).ToListAsync(cancellationToken);
                foreach (var item in remove)
                {
                    item.IsDeleted = true;
                }
                await _PoemTextTranslationRepository.UpdateRangeAsync(remove, cancellationToken);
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
        public async Task<ApiResult<ResPagination<PoemTextTranslationFilterDto>>> Filter(PoemTextTranslationSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<PoemTextTranslationFilterDto> Res = new ResPagination<PoemTextTranslationFilterDto>();

                var query = _PoemTextTranslationRepository.TableNoTracking
                    .ProjectTo<PoemTextTranslationFilterDto>(_mapper.ConfigurationProvider)
                    .Where(w => w.PoemTextPoemId == searchModel.PoemId && w.LanguageId == searchModel.LanguageId);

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

        //[AllowAnonymous]PoemId
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpGet("GetLanguage/{id:int}")]
        public async Task<ApiResult<ResPagination<PoemTextGetLanguageFilterDto>>> GetLanguage(int id, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<PoemTextGetLanguageFilterDto> Res = new ResPagination<PoemTextGetLanguageFilterDto>();

                var query =await _PoemTextTranslationRepository.TableNoTracking
                    .Where(w => w.PoemText.PoemId == id)
                    .ProjectTo<PoemTextGetLanguageFilterDto>(_mapper.ConfigurationProvider)
                    .GroupBy(w => w.LanguageId)
                    .Select(w => new PoemTextGetLanguageFilterDto
                    {
                        LanguageId = w.Key,
                        LanguageSymbol = w.FirstOrDefault().LanguageSymbol,
                        LanguageTitle = w.FirstOrDefault().LanguageTitle,
                        LanguageFormat = w.FirstOrDefault().LanguageFormat
                    })
                    .ToListAsync(cancellationToken);

                Res.Data = query;
                Res.ResultCount = query.Count;
                return Ok(Res);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }
    }
}
