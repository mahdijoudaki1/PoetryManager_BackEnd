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
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using WebFramework.Api;

namespace GVEX.API.Controllers.v1.Admin
{
    [ApiVersion("1")]
    public class AdminPoemController : BaseController
    {
        private readonly IRepository<Poem> _PoemRepository;
        private readonly IRepository<Author> _AuthorRepository;
        private readonly IRepository<Language> _LanguageRepository;
        private readonly IRepository<CategoryTitle> _CategoryRepository;
        private readonly IRepository<CategoryTree> _CategoryTreeRepository;
        private readonly IRepository<Praiser> _PraiserRepository;
        private readonly IRepository<PoemPraiser> _PoemPraiserRepository;
        private readonly IMapper _mapper;
        private readonly ISaveImage _SaveImage;

        public AdminPoemController(
        IRepository<Poem> PoemRepository,
        IRepository<CategoryTitle> CategoryRepository,
        IRepository<CategoryTree> CategoryTreeRepository,
        IRepository<PoemPraiser> PoemPraiserRepository,
        ISaveImage SaveImage,
        IMapper mapper,
        IRepository<Language> LanguageRepository,
        IRepository<Author> AuthorRepository,
        IRepository<Praiser> PraiserRepository,
        IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _CategoryTreeRepository = CategoryTreeRepository;
            _PoemRepository = PoemRepository;
            _CategoryRepository = CategoryRepository;
            _LanguageRepository = LanguageRepository;
            _AuthorRepository = AuthorRepository;
            _PoemPraiserRepository = PoemPraiserRepository;
            _PraiserRepository = PraiserRepository;
            _mapper = mapper;
            _SaveImage = SaveImage;
        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Create")]
        public async Task<ApiResult> Create(PoemDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var exist = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.BaseLanguageId);
                if (exist == null)
                    return BadRequest("Language not found.");

                var existCategory = await _CategoryTreeRepository.GetByIdAsync(cancellationToken, dto.CategoryTreeId);
                if (existCategory == null)
                    return BadRequest("Category not found.");

                var existAuthor = await _AuthorRepository.GetByIdAsync(cancellationToken, dto.AuthorId);
                if (existAuthor == null)
                    return BadRequest("Author not found.");

                Poem model = new Poem();
                model.Subject = dto.Subject;
                model.Description = dto.Description;
                model.BaseLanguageId = dto.BaseLanguageId;
                model.AuthorId = dto.AuthorId;
                model.CategoryTreeId = dto.CategoryTreeId;

                await _PoemRepository.AddAsync(model, cancellationToken);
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
        public async Task<ApiResult> Update(PoemDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var existCategory = await _CategoryTreeRepository.GetByIdAsync(cancellationToken, dto.CategoryTreeId);
                if (existCategory == null)
                    return BadRequest("Category not found.");

                var model = await _PoemRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (model == null)
                    return BadRequest("Poem not found.");

                var exist = await _LanguageRepository.GetByIdAsync(cancellationToken, dto.BaseLanguageId);
                if (exist == null)
                    return BadRequest("Language not found.");

                var existAuthor = await _AuthorRepository.GetByIdAsync(cancellationToken, dto.AuthorId);
                if (existAuthor == null)
                    return BadRequest("Author not found.");


                model.Subject = dto.Subject;
                model.Description = dto.Description;
                model.BaseLanguageId = dto.BaseLanguageId;
                model.AuthorId = dto.AuthorId;
                model.CategoryTreeId = dto.CategoryTreeId;


                await _PoemRepository.UpdateAsync(model, cancellationToken);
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
                var exist = await _PoemRepository.GetByIdAsync(cancellationToken, id);
                if (exist == null)
                    return BadRequest("Poem not found.");

                exist.IsDeleted = true;
                await _PoemRepository.UpdateAsync(exist, cancellationToken);
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        //[AllowAnonymous]
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("ChangeOffer/{id:int}")]
        public async Task<ApiResult> ChangeOffer(int id, CancellationToken cancellationToken)
        {
            try
            {
                var exist = await _PoemRepository.GetByIdAsync(cancellationToken, id);
                if (exist == null)
                    return BadRequest("Poem not found.");

                exist.IsOffer = !exist.IsOffer;
                await _PoemRepository.UpdateAsync(exist, cancellationToken);
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("Filter")]
        public async Task<ApiResult<ResPagination<PoemFilterDto>>> Filter(PoemSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<PoemFilterDto> Res = new ResPagination<PoemFilterDto>();
                var CountLan = await _LanguageRepository.TableNoTracking.CountAsync(cancellationToken) - 1;

                var query = _PoemRepository.TableNoTracking.Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (searchModel.IsOffer == null || w.IsOffer == searchModel.IsOffer)
                        && (searchModel.BaseLanguageId == null || searchModel.BaseLanguageId == 0 || w.BaseLanguageId == searchModel.BaseLanguageId)
                        && (searchModel.AuthorId == null || searchModel.AuthorId == 0 || w.AuthorId == searchModel.AuthorId)
                        && (string.IsNullOrWhiteSpace(searchModel.Subject) || w.Subject.Contains(searchModel.Subject))
                        && (string.IsNullOrWhiteSpace(searchModel.Description) || w.Description.Contains(searchModel.Description))
                        && (searchModel.IsAllTrans == null || ((w.PoemTranslations.Count() == CountLan) == searchModel.IsAllTrans))
                    ).ProjectTo<PoemFilterDto>(_mapper.ConfigurationProvider);

                var resultCount = await query.CountAsync(cancellationToken);

                if (searchModel.Pagination != null
                    && searchModel.Pagination.PageNumber > 0
                    && searchModel.Pagination.PageSize > 0)
                {
                    query = query.Skip((searchModel.Pagination.PageNumber - 1) * searchModel.Pagination.PageSize)
                                 .Take(searchModel.Pagination.PageSize);
                }

                var lstRes = await query.ToListAsync(cancellationToken);


                foreach (var item in lstRes)
                {
                    var treeTitles = new List<string>();

                    int? currentCategoryId = item.CategoryTreeId;

                    while (currentCategoryId != null && currentCategoryId != 0)
                    {
                        var category = await _CategoryTreeRepository.TableNoTracking
                            .Include(c => c.CategoryTitle)
                            .FirstOrDefaultAsync(c => c.Id == currentCategoryId, cancellationToken);

                        if (category == null)
                            break;

                        treeTitles.Insert(0, category.CategoryTitle?.Title); // یا Name

                        currentCategoryId = category.CategoryTreeSId;
                    }

                    item.FullTree = string.Join(" > ", treeTitles);
                }

                Res.Data = lstRes;
                Res.ResultCount = resultCount;
                return Ok(Res);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("SetPraiser")]
        public async Task<ApiResult> SetPraiser(SetPraiserDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var exist = await _PoemRepository.GetByIdAsync(cancellationToken, dto.PoemId);
                if (exist == null)
                    return BadRequest("Poem not found.");

                foreach (var item in dto.PraiserId)
                {
                    var existPraiser = await _PraiserRepository.GetByIdAsync(cancellationToken, item);
                    if (existPraiser == null)
                        return BadRequest("Praiser not found.");
                }
                var remove = await _PoemPraiserRepository.TableNoTracking.Where(w => w.PoemId == dto.PoemId).ToListAsync(cancellationToken);
                foreach (var item in remove)
                {
                    item.IsDeleted = true;
                }
                await _PoemPraiserRepository.UpdateRangeAsync(remove, cancellationToken);

                List<PoemPraiser> newItem = new List<PoemPraiser>();
                foreach (var item in dto.PraiserId)
                {
                    PoemPraiser poemPraiser = new PoemPraiser();
                    poemPraiser.PoemId = dto.PoemId;
                    poemPraiser.PraiserId = item;
                    newItem.Add(poemPraiser);
                }



                await _PoemPraiserRepository.AddRangeAsync(newItem, cancellationToken);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("GetPraiser/{id:int}")]
        public async Task<ApiResult<ResPagination<GetPraiserDto>>> GetPraiser(int id, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<GetPraiserDto> Res = new ResPagination<GetPraiserDto>();

                var item = await _PoemPraiserRepository.TableNoTracking.ProjectTo<GetPraiserDto>(_mapper.ConfigurationProvider).Where(w => w.PoemId == id).ToListAsync(cancellationToken);

                Res.Data = item;
                Res.ResultCount = item.Count;
                return Ok(Res);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}
