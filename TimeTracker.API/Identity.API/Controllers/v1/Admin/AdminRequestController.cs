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
    public class AdminRequestController : BaseController
    {
        private readonly IRepository<Request> _RequestRepository;
        private readonly IMapper _mapper;

        public AdminRequestController(
        IRepository<Request> RequestRepository,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _RequestRepository = RequestRepository;
            _mapper = mapper;
        }


        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("FilterRequest")]
        public async Task<ApiResult<ResPagination<RequestFilterDto>>> FilterRequest(RequestFilterSearchDto searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<RequestFilterDto> Res = new ResPagination<RequestFilterDto>();

                var query = _RequestRepository.TableNoTracking.ProjectTo<RequestFilterDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                         (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (string.IsNullOrWhiteSpace(searchModel.FullName) || w.FullName.Contains(searchModel.FullName))
                        && (string.IsNullOrWhiteSpace(searchModel.EmailAddress) || w.EmailAddress.Contains(searchModel.EmailAddress))
                        && (string.IsNullOrWhiteSpace(searchModel.PhoneNumber) || w.PhoneNumber.Contains(searchModel.PhoneNumber))
                        && (string.IsNullOrWhiteSpace(searchModel.Subject) || w.Subject.Contains(searchModel.Subject))
                        && (string.IsNullOrWhiteSpace(searchModel.Description) || w.Description.Contains(searchModel.Description))
                    );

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
