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
    public class AdminContactsController : BaseController
    {
        private readonly IRepository<Contacts> _ContactsRepository;
        private readonly IMapper _mapper;
        private readonly ISaveImage _SaveImage;

        public AdminContactsController(
            IRepository<Contacts> ContactsRepository,
            ISaveImage SaveImage,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _ContactsRepository = ContactsRepository;
            _mapper = mapper;
            _SaveImage = SaveImage;
        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<ContactsDto>>> Filter(ContactsSearchDto searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<ContactsDto> Res = new ResPagination<ContactsDto>();

                var query =  _ContactsRepository.TableNoTracking.ProjectTo<ContactsDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (string.IsNullOrWhiteSpace(searchModel.FullName) || w.FullName.Contains(searchModel.FullName))
                        && (string.IsNullOrWhiteSpace(searchModel.EmailAddress) || w.EmailAddress.Contains(searchModel.EmailAddress))
                        && (string.IsNullOrWhiteSpace(searchModel.PhoneNumber) || w.PhoneNumber.Contains(searchModel.PhoneNumber))
                        && (string.IsNullOrWhiteSpace(searchModel.Description) || w.Description.Contains(searchModel.Description))
                    );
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
