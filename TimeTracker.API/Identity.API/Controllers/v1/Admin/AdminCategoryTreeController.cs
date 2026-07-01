using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Repositories;
using Entities;
using GVEX.API.Models;
using GVEX.API.Models.Admin;
using Microsoft.AspNetCore.Authorization;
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
    public class AdminCategoryTreeController : BaseController
    {
        private readonly IRepository<CategoryTree> _CategoryTreeRepository;
        private readonly IMapper _mapper;

        public AdminCategoryTreeController(
        IRepository<CategoryTree> CategoryTreeRepository,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _CategoryTreeRepository = CategoryTreeRepository;
            _mapper = mapper;
        }


        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(CreateItemTreeDto dto, CancellationToken cancellationToken)
        {
            try
            {
                CategoryTree model = new CategoryTree();
                model.CategoryTreeSId = dto.CategoryTreeSId;
                model.CategoryTitleId = dto.CategoryTitleId;
                await _CategoryTreeRepository.AddAsync(model, cancellationToken);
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

                var exist = await _CategoryTreeRepository.GetByIdAsync(cancellationToken, id);
                if (exist == null)
                    return BadRequest("Category(Tree) not found.");

                var check = await _CategoryTreeRepository.TableNoTracking.Where(w => w.CategoryTreeSId == id).ToListAsync(cancellationToken);
                if (check.Count > 0)
                    return BadRequest("Cannot Remove Category(Tree).");

                exist.IsDeleted = true;
                await _CategoryTreeRepository.UpdateAsync(exist, cancellationToken);

                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpGet("Filter")]
        public async Task<ApiResult<ResPagination<CategoryParentFilterDto>>> Filter(CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<CategoryParentFilterDto> Res = new ResPagination<CategoryParentFilterDto>();

                var query = await _CategoryTreeRepository.TableNoTracking.ProjectTo<CategoryParentFilterDto>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);

                Res.Data = query;
                Res.ResultCount = query.Count;

                return Ok(Res);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


    }
}
