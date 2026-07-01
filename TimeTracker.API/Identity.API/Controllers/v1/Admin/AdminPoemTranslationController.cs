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
    public class AdminPoemTranslationController : BaseController
    {
        private readonly IRepository<PoemTranslation> _PoemTranslationRepository;
        private readonly IRepository<Poem> _PoemRepository;
        private readonly IRepository<Language> _LanguageRepository;
        private readonly IMapper _mapper;

        public AdminPoemTranslationController(
        IRepository<PoemTranslation> PoemTranslationRepository,
        IMapper mapper,
        IRepository<Language> LanguageRepository,
        IRepository<Poem> PoemRepository,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _PoemTranslationRepository = PoemTranslationRepository;
            _LanguageRepository = LanguageRepository;
            _PoemRepository = PoemRepository;
            _mapper = mapper;
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(PoemTranslationDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var exist = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (exist == null)
                    return BadRequest("Language not found.");

                var existPoem = await _PoemRepository.GetByIdAsync(cancellationToken, dto.PoemId);
                if (existPoem == null)
                    return BadRequest("Poem not found.");

                PoemTranslation model = new PoemTranslation();
                model.Subject = dto.Subject;
                model.Description = dto.Description;
                model.LanguageId = dto.LanguageId;
                model.PoemId = dto.PoemId;

                await _PoemTranslationRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update(PoemTranslationDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _PoemTranslationRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("PoemTranslation not found.");

                var exist = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (exist == null)
                    return BadRequest("Language not found.");

                var existPoem = await _PoemRepository.GetByIdAsync(cancellationToken, dto.PoemId);
                if (existPoem == null)
                    return BadRequest("Poem not found.");


                model.Subject = dto.Subject;
                model.Description = dto.Description;
                model.LanguageId = dto.LanguageId;
                model.PoemId = dto.PoemId;

                await _PoemTranslationRepository.UpdateAsync(model, cancellationToken);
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
                var exist = await _PoemTranslationRepository.GetByIdAsync(cancellationToken, id);
                if (exist == null)
                    return BadRequest("PoemTranslation not found.");

                exist.IsDeleted = true;
                await _PoemTranslationRepository.UpdateAsync(exist, cancellationToken);
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<PoemTranslationFilterDto>>> Filter(PoemTranslationSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<PoemTranslationFilterDto> Res = new ResPagination<PoemTranslationFilterDto>();

                var query = _PoemTranslationRepository.TableNoTracking
                    .ProjectTo<PoemTranslationFilterDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (searchModel.LanguageId == null || searchModel.LanguageId == 0 || w.LanguageId == searchModel.LanguageId)
                        && (searchModel.PoemId == null || searchModel.PoemId == 0 || w.PoemId == searchModel.PoemId)
                        && (string.IsNullOrWhiteSpace(searchModel.Subject) || w.Subject.Contains(searchModel.Subject))
                        && (string.IsNullOrWhiteSpace(searchModel.Description) || w.Description.Contains(searchModel.Description))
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
