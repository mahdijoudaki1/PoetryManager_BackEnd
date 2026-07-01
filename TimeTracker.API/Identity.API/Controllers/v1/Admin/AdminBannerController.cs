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
    public class AdminBannerController : BaseController
    {
        private readonly IRepository<Banner> _BannerRepository;
        private readonly IMapper _mapper;
        private readonly ISaveImage _SaveImage;

        public AdminBannerController(
            IRepository<Banner> BannerRepository,
            ISaveImage SaveImage,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _BannerRepository = BannerRepository;
            _mapper = mapper;
            _SaveImage = SaveImage;
        }
        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create([FromForm] BannerCrDto dto, CancellationToken cancellationToken)
        {
            try
            {

                Banner model = new Banner();
                model.Title = dto.Title;
                model.Url = dto.Url;

                if (dto.LinkImage != null && dto.LinkImage.Length > 0)
                {
                    var profilePicturePath = await _SaveImage.SavePictureAsync(dto.LinkImage);
                    if (profilePicturePath.Status)
                    {
                        model.LinkImage = profilePicturePath.Link;
                    }
                }


                await _BannerRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update([FromForm] BannerCrDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _BannerRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("Banner not found.");

                model.Title = dto.Title;
                model.Url = dto.Url;


                if (dto.LinkImage != null && dto.LinkImage.Length > 0)
                {
                    var profilePicturePath = await _SaveImage.SavePictureAsync(dto.LinkImage);
                    if (profilePicturePath.Status)
                    {
                        model.LinkImage = profilePicturePath.Link;
                    }
                }


                await _BannerRepository.UpdateAsync(model, cancellationToken);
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
                var Banner = await _BannerRepository.GetByIdAsync(cancellationToken, id);
                if (Banner == null)
                    return BadRequest("Banner not found.");
                Banner.IsDeleted = true;
                await _BannerRepository.UpdateAsync(Banner, cancellationToken);

                return Ok();
            }


            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<BannerDto>>> Filter(BannerDto searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<BannerDto> Res = new ResPagination<BannerDto>();

                var query = await _BannerRepository.TableNoTracking.ProjectTo<BannerDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (string.IsNullOrWhiteSpace(searchModel.Title) || w.Title.Contains(searchModel.Title))
                        && (string.IsNullOrWhiteSpace(searchModel.Url) || w.Url.Contains(searchModel.Url))
                    ).ToListAsync(cancellationToken);

                // تعداد کل نتایج بدون در نظر گرفتن صفحه بندی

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
