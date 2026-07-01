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
    public class AdminBaseTextController : BaseController
    {
        private readonly IRepository<BaseText> _BaseTextRepository;
        private readonly IRepository<BaseTextTranslation> _BaseTextTranslationRepository;
        private readonly IMapper _mapper;

        public AdminBaseTextController(
            IRepository<BaseText> BaseTextRepository,
            IRepository<BaseTextTranslation> BaseTextTranslationRepository,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _BaseTextRepository = BaseTextRepository;
            _BaseTextTranslationRepository = BaseTextTranslationRepository;
            _mapper = mapper;
        }
        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(BaseTextCrDto dto, CancellationToken cancellationToken)
        {
            try
            {
                BaseText model = new BaseText();
                model.Text = dto.Text;

                await _BaseTextRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update(BaseTextCrDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _BaseTextRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("BaseText not found.");

                model.Text = dto.Text;

                await _BaseTextRepository.UpdateAsync(model, cancellationToken);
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
                var BaseText = await _BaseTextRepository.GetByIdAsync(cancellationToken, id);
                if (BaseText == null)
                    return BadRequest("BaseText not found.");

                // حذف نرم خود BaseText
                BaseText.IsDeleted = true;
                await _BaseTextRepository.UpdateAsync(BaseText, cancellationToken);

                // حذف نرم BaseTextTranslations
                var BaseTextTranslations = await _BaseTextTranslationRepository
                    .Table
                    .Where(x => x.BaseTextId == id)
                    .ToListAsync(cancellationToken);
                foreach (var item in BaseTextTranslations)
                {
                    item.IsDeleted = true;
                }
                await _BaseTextTranslationRepository.UpdateRangeAsync(BaseTextTranslations, cancellationToken);

                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<BaseTextCrDto>>> Filter(BaseTextCrDto searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<BaseTextCrDto> Res = new ResPagination<BaseTextCrDto>();

                var data = await _BaseTextRepository.TableNoTracking.ProjectTo<BaseTextCrDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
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
