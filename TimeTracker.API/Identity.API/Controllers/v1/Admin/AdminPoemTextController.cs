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
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WebFramework.Api;

namespace GVEX.API.Controllers.v1.Admin
{
    [ApiVersion("1")]
    public class AdminPoemTextController : BaseController
    {
        private readonly IRepository<PoemText> _PoemTextRepository;
        private readonly IRepository<Language> _LanguageRepository;
        private readonly IRepository<Poem> _PoemRepository;
        private readonly IMapper _mapper;

        public AdminPoemTextController(
        IRepository<PoemText> PoemTextRepository,
        IRepository<Language> LanguageRepository,
        IMapper mapper,
        IRepository<Poem> PoemRepository,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _LanguageRepository = LanguageRepository;
            _PoemTextRepository = PoemTextRepository;
            _PoemRepository = PoemRepository;
            _mapper = mapper;
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(PoemTextEditesDto dto, CancellationToken cancellationToken)
        {
            try
            {
                if (await _PoemTextRepository.TableNoTracking.AnyAsync(w => w.PoemId == dto.PoemId, cancellationToken))
                    return BadRequest("Poem already has text.");

                var existPoem = await _PoemRepository.GetByIdAsync(cancellationToken, dto.PoemId);
                if (existPoem == null)
                    return BadRequest("Poem not found.");

                List<PoemText> lst = new List<PoemText>();
                for (global::System.Int32 i = 1; i <= dto.PoemLines.Count; i++)
                {
                    PoemText model = new PoemText();
                    model.PoemLines = dto.PoemLines[i - 1].PoemLines;
                    model.Order = i;
                    model.PoemId = dto.PoemId;
                    lst.Add(model);
                }

                await _PoemTextRepository.AddRangeAsync(lst, cancellationToken);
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
        public async Task<ApiResult> Update(PoemTextEditesDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var existPoem = await _PoemRepository.GetByIdAsync(cancellationToken, dto.PoemId);
                if (existPoem == null)
                    return BadRequest("Poem not found.");

                var olds = await _PoemTextRepository.Table.Where(w => w.PoemId == dto.PoemId).ToListAsync(cancellationToken);
                var incoming = (dto.PoemLines ?? new List<PoemTextEditeDto>()).Select((x, idx) => new
                {
                    Id = x.PoemLinesId,
                    Text = (x.PoemLines ?? string.Empty).Trim(),
                    Order = idx + 1
                }).ToList();

                var incomingIds = incoming.Where(i => i.Id > 0).Select(i => i.Id).ToHashSet();

                foreach (var item in olds)
                {
                    var check = incoming.FirstOrDefault(w => w.Id == item.Id);
                    if (check != null)
                    {
                        item.PoemLines = check.Text;
                        item.Order = check.Order;
                    }
                    else
                    {
                        item.IsDeleted = true;
                    }
                }
                await _PoemTextRepository.UpdateRangeAsync(olds, cancellationToken);

                var toAdd = incoming.Where(i => i.Id <= 0)
                            .Select(i => new PoemText
                            {
                                PoemId = dto.PoemId,
                                PoemLines = i.Text,
                                Order = i.Order,
                                IsDeleted = false
                            })
                            .ToList();

                if (toAdd.Count > 0)
                    await _PoemTextRepository.AddRangeAsync(toAdd, cancellationToken);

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
                var existPoem = await _PoemRepository.GetByIdAsync(cancellationToken, id);
                if (existPoem == null)
                    return BadRequest("Poem not found.");


                var remo = await _PoemTextRepository.TableNoTracking.Where(w => w.PoemId == id).ToListAsync(cancellationToken);
                foreach (var item in remo)
                {
                    item.IsDeleted = true;
                }
                await _PoemTextRepository.UpdateRangeAsync(remo, cancellationToken);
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
        public async Task<ApiResult<ResPagination<PoemTextFilterDto>>> Filter(PoemTextSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<PoemTextFilterDto> Res = new ResPagination<PoemTextFilterDto>();
                var CountLan = await _LanguageRepository.TableNoTracking.CountAsync(cancellationToken) - 1;

                var query = _PoemTextRepository.TableNoTracking
                    .Where(w =>
                    (w.PoemId == searchModel.PoemId)
                    && (searchModel.IsAllTrans == null || ((w.PoemTextTranslations.Count() == CountLan) == searchModel.IsAllTrans))
                    ).ProjectTo<PoemTextFilterDto>(_mapper.ConfigurationProvider);
                query = query.OrderBy(w => w.Order);
                var resultCount = await query.CountAsync(cancellationToken);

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
