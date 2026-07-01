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
    public class AdminLinksController : BaseController
    {
        private readonly IRepository<Links> _LinksRepository;
        private readonly IRepository<Language> _LanguageRepository;
        private readonly IRepository<Poem> _PoemRepository;
        private readonly IMapper _mapper;
        private readonly ISaveImage _SaveImage;

        public AdminLinksController(
        IRepository<Links> LinksRepository,
        ISaveImage SaveImage,
        IMapper mapper,
        IRepository<Poem> PoemRepository,
        IRepository<Language> LanguageRepository,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _LinksRepository = LinksRepository;
            _PoemRepository = PoemRepository;
            _LanguageRepository = LanguageRepository;
            _mapper = mapper;
            _SaveImage = SaveImage;
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(LinksDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var exist = await _PoemRepository.GetByIdAsync(cancellationToken, dto.PoemId);
                if (exist == null)
                    return BadRequest("Poem not found.");
                var existLanguage = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.LanguageId);
                if (existLanguage == null)
                    return BadRequest("Language not found.");
                Links model = new Links();
                model.Site = dto.Site;
                model.LinkPage = dto.LinkPage;
                model.LinkEmbed = dto.LinkEmbed;
                model.Format = dto.Format;
                model.Description = dto.Description;
                model.LanguageId = dto.LanguageId;
                model.PoemId = dto.PoemId;

                await _LinksRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update(LinksDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _LinksRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("Links not found.");



                model.Site = dto.Site;
                model.LinkPage = dto.LinkPage;
                model.LinkEmbed = dto.LinkEmbed;
                model.Format = dto.Format;
                model.Description = dto.Description;

                await _LinksRepository.UpdateAsync(model, cancellationToken);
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
                var exist = await _LinksRepository.GetByIdAsync(cancellationToken, id);
                if (exist == null)
                    return BadRequest("Links not found.");

                exist.IsDeleted = true;
                await _LinksRepository.UpdateAsync(exist, cancellationToken);
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<LinksResFilterDto>>> Filter(LinksSearchDto searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<LinksResFilterDto> Res = new ResPagination<LinksResFilterDto>();

                var lstRes = await _LinksRepository.TableNoTracking.ProjectTo<LinksResFilterDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                         (searchModel.PoemId == null || searchModel.PoemId == 0 || w.PoemId == searchModel.PoemId)
                        && (searchModel.LanguageId == null || searchModel.LanguageId == 0 || w.LanguageId == searchModel.LanguageId)
                        && (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                    ).ToListAsync(cancellationToken);

                Res.Data = lstRes;
                Res.ResultCount = lstRes.Count;
                return Ok(Res);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

    }
}
