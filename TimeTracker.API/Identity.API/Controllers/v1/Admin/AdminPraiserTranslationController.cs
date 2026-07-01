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
    public class AdminPraiserTranslationController : BaseController
    {
        private readonly IRepository<PraiserTranslation> _PraiserTranslationRepository;
        private readonly IRepository<Praiser> _PraiserRepository;
        private readonly IRepository<Language> _LanguageRepository;
        private readonly IMapper _mapper;

        public AdminPraiserTranslationController(
        IRepository<PraiserTranslation> PraiserTranslationRepository,
        IMapper mapper,
        IRepository<Language> LanguageRepository,
        IRepository<Praiser> PraiserRepository,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _PraiserTranslationRepository = PraiserTranslationRepository;
            _LanguageRepository = LanguageRepository;
            _PraiserRepository = PraiserRepository;
            _mapper = mapper;
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(PraiserTranslationDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var exist = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (exist == null)
                    return BadRequest("Language not found.");

                var existPraiser = await _PraiserRepository.GetByIdAsync(cancellationToken, dto.PraiserId);
                if (existPraiser == null)
                    return BadRequest("Praiser not found.");

                PraiserTranslation model = new PraiserTranslation();
                model.FullName = dto.FullName;
                model.Biography = dto.Biography;
                model.LanguageId = dto.LanguageId;
                model.PraiserId = dto.PraiserId;

                await _PraiserTranslationRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update(PraiserTranslationDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _PraiserTranslationRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("PraiserTranslation not found.");

                var exist = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (exist == null)
                    return BadRequest("Language not found.");

                var existPraiser = await _PraiserRepository.GetByIdAsync(cancellationToken, dto.PraiserId);
                if (existPraiser == null)
                    return BadRequest("Praiser not found.");


                model.FullName = dto.FullName;
                model.Biography = dto.Biography;
                model.LanguageId = dto.LanguageId;
                model.PraiserId = dto.PraiserId;

                await _PraiserTranslationRepository.UpdateAsync(model, cancellationToken);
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
                var exist = await _PraiserTranslationRepository.GetByIdAsync(cancellationToken, id);
                if (exist == null)
                    return BadRequest("PraiserTranslation not found.");

                exist.IsDeleted = true;
                await _PraiserTranslationRepository.UpdateAsync(exist, cancellationToken);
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
        public async Task<ApiResult<ResPagination<PraiserTranslationFilterDto>>> Filter(PraiserTranslationSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<PraiserTranslationFilterDto> Res = new ResPagination<PraiserTranslationFilterDto>();

                var query = _PraiserTranslationRepository.TableNoTracking.ProjectTo<PraiserTranslationFilterDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (searchModel.LanguageId == null || searchModel.LanguageId == 0 || w.LanguageId == searchModel.LanguageId)
                        && (searchModel.PraiserId == null || searchModel.PraiserId == 0 || w.PraiserId == searchModel.PraiserId)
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
