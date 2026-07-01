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
    public class AdminBaseTextTranslationController : BaseController
    {
        private readonly IRepository<BaseTextTranslation> _BaseTextTranslationRepository;
        private readonly IRepository<BaseText> _BaseTextRepository;
        private readonly IRepository<Language> _LanguageRepository;
        private readonly IMapper _mapper;

        public AdminBaseTextTranslationController(
        IRepository<BaseTextTranslation> BaseTextTranslationRepository,
        IMapper mapper,
        IRepository<Language> LanguageRepository,
        IRepository<BaseText> BaseTextRepository,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _BaseTextTranslationRepository = BaseTextTranslationRepository;
            _LanguageRepository = LanguageRepository;
            _BaseTextRepository = BaseTextRepository;
            _mapper = mapper;
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(BaseTextTranslationDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var exist = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (exist == null)
                    return BadRequest("Language not found.");

                var existBaseText = await _BaseTextRepository.GetByIdAsync(cancellationToken, dto.BaseTextId);
                if (existBaseText == null)
                    return BadRequest("BaseText not found.");

                BaseTextTranslation model = new BaseTextTranslation();
                model.Text = dto.Text;
                model.LanguageId = dto.LanguageId;
                model.BaseTextId = dto.BaseTextId;

                await _BaseTextTranslationRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update(BaseTextTranslationDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _BaseTextTranslationRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("BaseTextTranslation not found.");

                var exist = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (exist == null)
                    return BadRequest("Language not found.");

                var existBaseText = await _BaseTextRepository.GetByIdAsync(cancellationToken, dto.BaseTextId);
                if (existBaseText == null)
                    return BadRequest("BaseText not found.");


                model.Text = dto.Text;
                model.LanguageId = dto.LanguageId;
                model.BaseTextId = dto.BaseTextId;

                await _BaseTextTranslationRepository.UpdateAsync(model, cancellationToken);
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
                var exist = await _BaseTextTranslationRepository.GetByIdAsync(cancellationToken, id);
                if (exist == null)
                    return BadRequest("BaseTextTranslation not found.");

                exist.IsDeleted = true;
                await _BaseTextTranslationRepository.UpdateAsync(exist, cancellationToken);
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
        public async Task<ApiResult<ResPagination<BaseTextTranslationSearchDto>>> Filter(BaseTextTranslationDto searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<BaseTextTranslationSearchDto> Res = new ResPagination<BaseTextTranslationSearchDto>();

                var data = await _BaseTextTranslationRepository.TableNoTracking.ProjectTo<BaseTextTranslationSearchDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (searchModel.LanguageId == null || searchModel.LanguageId == 0 || w.LanguageId == searchModel.LanguageId)
                        && (searchModel.BaseTextId == null || searchModel.BaseTextId == 0 || w.BaseTextId == searchModel.BaseTextId)
                        && (string.IsNullOrWhiteSpace(searchModel.Text) || w.Text.Contains(searchModel.Text))
                    ).ToListAsync(cancellationToken);


                Res.Data = data;
                Res.ResultCount = data.Count;
                return Ok(Res);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }
    }
}
