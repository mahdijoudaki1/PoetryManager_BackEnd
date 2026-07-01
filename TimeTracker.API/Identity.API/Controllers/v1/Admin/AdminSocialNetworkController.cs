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
    public class AdminSocialNetworkController : BaseController
    {
        private readonly IRepository<SocialNetwork> _SocialNetworkRepository;
        private readonly IMapper _mapper;
        private readonly ISaveImage _SaveImage;

        public AdminSocialNetworkController(
            IRepository<SocialNetwork> SocialNetworkRepository,
            ISaveImage SaveImage,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _SocialNetworkRepository = SocialNetworkRepository;
            _mapper = mapper;
            _SaveImage = SaveImage;
        }
        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create([FromForm] SocialNetworkCrDto dto, CancellationToken cancellationToken)
        {
            try
            {

                SocialNetwork model = new SocialNetwork();
                model.Title = dto.Title;
                model.Link = dto.Link;

                if (dto.LinkImage != null && dto.LinkImage.Length > 0)
                {
                    var profilePicturePath = await _SaveImage.SavePictureAsync(dto.LinkImage);
                    if (profilePicturePath.Status)
                    {
                        model.LinkImage = profilePicturePath.Link;
                    }
                }


                await _SocialNetworkRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update([FromForm] SocialNetworkCrDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _SocialNetworkRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("SocialNetwork not found.");

                model.Title = dto.Title;
                model.Link = dto.Link;


                if (dto.LinkImage != null && dto.LinkImage.Length > 0)
                {
                    var profilePicturePath = await _SaveImage.SavePictureAsync(dto.LinkImage);
                    if (profilePicturePath.Status)
                    {
                        model.LinkImage = profilePicturePath.Link;
                    }
                }


                await _SocialNetworkRepository.UpdateAsync(model, cancellationToken);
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
                var SocialNetwork = await _SocialNetworkRepository.GetByIdAsync(cancellationToken, id);
                if (SocialNetwork == null)
                    return BadRequest("SocialNetwork not found.");
                SocialNetwork.IsDeleted = true;
                await _SocialNetworkRepository.UpdateAsync(SocialNetwork, cancellationToken);

                return Ok();
            }


            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<SocialNetworkDto>>> Filter(SocialNetworkDto searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<SocialNetworkDto> Res = new ResPagination<SocialNetworkDto>();

                var query = await _SocialNetworkRepository.TableNoTracking.ProjectTo<SocialNetworkDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (string.IsNullOrWhiteSpace(searchModel.Title) || w.Title.Contains(searchModel.Title))
                        && (string.IsNullOrWhiteSpace(searchModel.Link) || w.Link.Contains(searchModel.Link))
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
