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
    public class AdminInfoController : BaseController
    {
        private readonly IRepository<Info> _InfoRepository;
        private readonly IRepository<InfoTranslation> _InfoTranslationRepository;
        private readonly IMapper _mapper;

        public AdminInfoController(
            IRepository<Info> InfoRepository,
            IRepository<InfoTranslation> InfoTranslationRepository,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _InfoRepository = InfoRepository;
            _InfoTranslationRepository = InfoTranslationRepository;
            _mapper = mapper;
        }
        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(InfoDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _InfoRepository.TableNoTracking.FirstOrDefaultAsync(cancellationToken);
                if (model == null)
                {

                    Info modelNew = new Info();
                    modelNew.InfoText = dto.InfoText;
                    modelNew.HelpText = dto.HelpText;
                    modelNew.ConnectText = dto.ConnectText;
                    modelNew.RequestText = dto.RequestText;
                    modelNew.CollaborationRequestText = dto.CollaborationRequestText;
                    await _InfoRepository.AddAsync(modelNew, cancellationToken);
                }
                else
                {
                    model.InfoText = dto.InfoText;
                    model.HelpText = dto.HelpText;
                    model.ConnectText = dto.ConnectText;
                    model.RequestText = dto.RequestText;
                    model.CollaborationRequestText = dto.CollaborationRequestText;

                    await _InfoRepository.UpdateAsync(model, cancellationToken);

                }
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpGet("Filter")]
        public async Task<ApiResult<InfoDto>> Filter(CancellationToken cancellationToken)
        {
            try
            {
                var Res = await _InfoRepository.TableNoTracking.ProjectTo<InfoDto>(_mapper.ConfigurationProvider).FirstOrDefaultAsync(cancellationToken);
                return Ok(Res);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("CreateTranslation")]
        public async Task<ApiResult> CreateTranslation(InfoTranslationDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var checkInfi = await _InfoRepository.TableNoTracking.FirstOrDefaultAsync(cancellationToken);
                if (checkInfi == null)
                {
                    return BadRequest("Info Not Found");
                }
                var model = await _InfoTranslationRepository.TableNoTracking.Where(w => w.LanguageId == dto.LanguageId).FirstOrDefaultAsync(cancellationToken);
                if (model == null)
                {
                    InfoTranslation modelNew = new InfoTranslation();
                    modelNew.InfoText = dto.InfoText;
                    modelNew.HelpText = dto.HelpText;
                    modelNew.ConnectText = dto.ConnectText;
                    modelNew.RequestText = dto.RequestText;
                    modelNew.CollaborationRequestText = dto.CollaborationRequestText;
                    modelNew.LanguageId = dto.LanguageId;
                    modelNew.InfoId = checkInfi.Id;
                    await _InfoTranslationRepository.AddAsync(modelNew, cancellationToken);
                }
                else
                {

                    model.InfoText = dto.InfoText;
                    model.HelpText = dto.HelpText;
                    model.ConnectText = dto.ConnectText;
                    model.LanguageId = dto.LanguageId;
                    model.CollaborationRequestText = dto.CollaborationRequestText;
                    model.RequestText = dto.RequestText;
                    await _InfoTranslationRepository.UpdateAsync(model, cancellationToken);

                }
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("DeleteTranslation/{id:int}")]
        public async Task<ApiResult> DeleteTranslation(int id, CancellationToken cancellationToken)
        {
            try
            {
                var Info = await _InfoTranslationRepository.GetByIdAsync(cancellationToken, id);
                if (Info == null)
                    return BadRequest("InfoTranslation not found.");
                Info.IsDeleted = true;
                await _InfoTranslationRepository.UpdateAsync(Info, cancellationToken);

                return Ok();
            }


            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpGet("FilterTranslation/{id:int}")]
        public async Task<ApiResult<ResPagination<InfoTranslationDto>>> FilterTranslation(int id, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<InfoTranslationDto> Res = new ResPagination<InfoTranslationDto>();

                var query = await _InfoTranslationRepository.TableNoTracking.Where(w => (id == 0 || w.LanguageId == id)
).ProjectTo<InfoTranslationDto>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);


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
