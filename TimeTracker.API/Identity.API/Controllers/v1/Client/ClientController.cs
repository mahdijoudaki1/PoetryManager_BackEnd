using Data.Repositories;
using Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using WebFramework.Api;
using System.Linq;
using System;
using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using GVEX.API.Models.Client;
using GVEX.API.Models;
using System.Collections.Generic;
using GVEX.API.Models.Admin;
using Services;
using Data.Migrations;
using Org.BouncyCastle.Ocsp;
using System.Net.Http;
using System.Net.Http.Json;
using IP3Country;
using System.Text.Json;
using System.IO;
using Common;
using Services.SaveImage;

namespace GVEX.API.Controllers.v1.Client
{
    [ApiVersion("1")]
    public class ClientController : BaseController
    {
        private readonly IRepository<User> _UserRepository;
        private readonly IRepository<Banner> _BannerRepository;
        private readonly IRepository<BaseText> _BaseTextRepository;
        private readonly IRepository<Links> _LinksRepository;
        private readonly IRepository<Country> _CountryRepository;
        private readonly IRepository<City> _CityRepository;
        private readonly IRepository<Entities.Panel> _PanelRepository;
        private readonly IRepository<CategoryTitle> _CategoryRepository;
        private readonly IRepository<CategoryTranslation> _CategoryTranslationRepository;
        private readonly IRepository<CategoryTree> _CategoryTreeRepository;
        private readonly IRepository<Language> _LanguageRepository;
        private readonly IRepository<Author> _AuthorRepository;
        private readonly IRepository<AuthorTranslation> _AuthorTranslationRepository;
        private readonly IRepository<Poem> _PoemRepository;
        private readonly IRepository<PoemTranslation> _PoemTranslationRepository;
        private readonly IRepository<PoemText> _PoemTextRepository;
        private readonly IRepository<PoemTextTranslation> _PoemTextTranslationRepository;
        private readonly IRepository<Praiser> _PraiserRepository;
        private readonly IRepository<PraiserTranslation> _PraiserTranslationRepository;
        private readonly IRepository<CollaborationRequests> _CollaborationRequestsRepository;
        private readonly IRepository<SocialNetwork> _SocialNetworkRepository;
        private readonly IRepository<Request> _RequestRepository;
        private readonly IRepository<Info> _InfoRepository;
        private readonly IRepository<Contacts> _ContactsRepository;
        private readonly IMapper _mapper;
        private readonly ISaveImage _SaveImage;

        public ClientController(
            IRepository<User> UserRepository,
            IRepository<Banner> BannerRepository,
            IRepository<BaseText> BaseTextRepository,
            IRepository<Links> LinksRepository,
            IRepository<Entities.Panel> PanelRepository,
            IRepository<CategoryTitle> CategoryRepository,
            IRepository<PraiserTranslation> PraiserTranslationRepository,
            IRepository<CategoryTranslation> CategoryTranslationRepository,
            IRepository<Country> CountryRepository,
            IRepository<PoemTranslation> PoemTranslationRepository,
            IRepository<City> CityRepository,
            IRepository<CategoryTree> CategoryTreeRepository,
            IRepository<Language> LanguageRepository,
            IRepository<Poem> PoemRepository,
            IRepository<PoemText> PoemTextRepository,
            IRepository<Praiser> PraiserRepository,
            IRepository<Author> AuthorRepository,
            IRepository<AuthorTranslation> AuthorTranslationRepository,
            IRepository<PoemTextTranslation> PoemTextTranslationRepository,
            IRepository<SocialNetwork> SocialNetworkRepository,
            IRepository<CollaborationRequests> CollaborationRequestsRepository,
            IRepository<Request> RequestRepository,
            IRepository<Info> InfoRepository,
            IRepository<Contacts> ContactsRepository,
            IHttpContextAccessor httpContextAccessor,
            ISaveImage SaveImage,
            IMapper mapper
            ) : base(httpContextAccessor)
        {
            _mapper = mapper;
            _CityRepository = CityRepository;
            _BannerRepository = BannerRepository;
            _BaseTextRepository = BaseTextRepository;
            _LinksRepository = LinksRepository;
            _CountryRepository = CountryRepository;
            _PraiserTranslationRepository = PraiserTranslationRepository;
            _PoemTranslationRepository = PoemTranslationRepository;
            _PanelRepository = PanelRepository;
            _UserRepository = UserRepository;
            _CategoryTranslationRepository = CategoryTranslationRepository;
            _CategoryRepository = CategoryRepository;
            _CategoryTreeRepository = CategoryTreeRepository;
            _LanguageRepository = LanguageRepository;
            _AuthorRepository = AuthorRepository;
            _AuthorTranslationRepository = AuthorTranslationRepository;
            _PraiserRepository = PraiserRepository;
            _PoemRepository = PoemRepository;
            _PoemTextRepository = PoemTextRepository;
            _PoemTextTranslationRepository = PoemTextTranslationRepository;
            _CollaborationRequestsRepository = CollaborationRequestsRepository;
            _SocialNetworkRepository = SocialNetworkRepository;
            _RequestRepository = RequestRepository;
            _InfoRepository = InfoRepository;
            _ContactsRepository = ContactsRepository;
            _SaveImage = SaveImage;

        }

        private async Task<int> GetLang(int? userId, int? languageId, CancellationToken cancellationToken)
        {
            try
            {

                if (languageId > 0)
                {
                    var lang = await _LanguageRepository.GetByIdAsync(cancellationToken, languageId);
                    if (lang != null)
                        return languageId.Value;
                }

                if (userId > 0)
                {
                    var user = await _UserRepository.GetByIdAsync(cancellationToken, userId);
                    if (user?.LanguageId > 0)
                    {
                        var lang = await _LanguageRepository.GetByIdAsync(cancellationToken, user.LanguageId);
                        if (lang != null)
                            return user.LanguageId.Value;
                    }
                }

                var baseLang = await _PanelRepository.TableNoTracking
                    .Where(w => w.Name == "BaseLanguage")
                    .FirstOrDefaultAsync(cancellationToken);

                if (baseLang != null)
                {
                    var lang = await _LanguageRepository.GetByIdAsync(cancellationToken, baseLang.Value);
                    if (lang != null)
                        return Convert.ToInt32(baseLang.Value);
                }

                var firstLang = await _LanguageRepository.TableNoTracking.FirstOrDefaultAsync(cancellationToken);
                return firstLang?.Id ?? 0;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        [AllowAnonymous]
        [HttpPost("GetInfo")]
        public async Task<ApiResult<ResPagination<InfoDto>>> GetInfo(ClientBaseNonRegisterDto dto, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<InfoDto> Res = new ResPagination<InfoDto>();
                var lang = await GetLang(userId, dto.LanguageId, cancellationToken);

                var query = await _InfoRepository.TableNoTracking.Select(w => new InfoDto
                {
                    Id = w.Id,
                    InfoText = w.InfoText,
                    HelpText = w.HelpText,
                    ConnectText = w.ConnectText,
                    RequestText = w.RequestText,
                    CollaborationRequestText = w.CollaborationRequestText,
                    InfoTranslation = w.InfoTranslations != null ? w.InfoTranslations.Where(e => e.LanguageId == lang).ToList() : new List<InfoTranslation>()
                }).ToListAsync(cancellationToken);


                Res.Data = query;
                Res.ResultCount = query.Count;
                return Ok(Res);
            }
            catch (System.Exception e)
            {

                return BadRequest(e.Message);
            }
        }

        [AllowAnonymous]
        [HttpGet("GetLanguage")]
        public async Task<ApiResult<ResPagination<ClientLanguageDto>>> GetLanguage(CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<ClientLanguageDto> res = new ResPagination<ClientLanguageDto>();
                var data = await _LanguageRepository.TableNoTracking.Where(w => w.IsInterface).ProjectTo<ClientLanguageDto>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);


                Common.Utilities.StringExtensions.Logger(Common.Utilities.StringExtensions.LogType.Information, "Lang", "Lang", "start");
                var ip = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
                Common.Utilities.StringExtensions.Logger(Common.Utilities.StringExtensions.LogType.Information, "Lang", "Ip1", ip);

                if (string.IsNullOrEmpty(ip))
                {
                    ip = HttpContext.Connection.RemoteIpAddress?.ToString();
                    if (ip == "::1") ip = "95.38.27.0";
                    if (ip == "127.0.0.1") ip = "95.38.27.0";
                }
                Common.Utilities.StringExtensions.Logger(Common.Utilities.StringExtensions.LogType.Information, "Lang", "Ip2", ip);

                if (!string.IsNullOrEmpty(ip))
                {
                    var countryCode = CountryLookup.LookupIPStr(ip);
                    Common.Utilities.StringExtensions.Logger(Common.Utilities.StringExtensions.LogType.Information, "Lang", "countryCode", countryCode);
                    if (!string.IsNullOrEmpty(countryCode))
                    {
                        var json = System.IO.File.ReadAllText("country-languages.json");
                        Common.Utilities.StringExtensions.Logger(Common.Utilities.StringExtensions.LogType.Information, "Lang", "json", json);

                        var countryLanguages = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

                        var language = countryLanguages.ContainsKey(countryCode) ? countryLanguages[countryCode] : "en";

                        Common.Utilities.StringExtensions.Logger(Common.Utilities.StringExtensions.LogType.Information, "Lang", "language", language);

                        if (!string.IsNullOrEmpty(language))
                        {
                            var item = data.Find(w => w.Symbol == language);
                            if (item != null)
                            {
                                Common.Utilities.StringExtensions.Logger(Common.Utilities.StringExtensions.LogType.Information, "Lang", "+", "+");
                                item.IsOffer = true;
                            }
                        }

                    }
                }

                res.Data = data ?? new List<ClientLanguageDto>();
                res.ResultCount = data?.Count ?? 0;
                return Ok(res);
            }
            catch (System.Exception e)
            {

                return BadRequest(e.Message);
            }
        }

        [AllowAnonymous]
        [HttpGet("GetSocialNetwork")]
        public async Task<ApiResult<ResPagination<SocialNetworkDto>>> GetSocialNetwork(CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<SocialNetworkDto> Res = new ResPagination<SocialNetworkDto>();

                var query = await _SocialNetworkRepository.TableNoTracking.ProjectTo<SocialNetworkDto>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);

                Res.Data = query;
                Res.ResultCount = query.Count;
                return Ok(Res);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [AllowAnonymous]
        [HttpPost("GetBanner")]
        public async Task<ApiResult<ResPagination<BannerDto>>> GetBanner(CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<BannerDto> Res = new ResPagination<BannerDto>();

                var query = await _BannerRepository.TableNoTracking.ProjectTo<BannerDto>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);

                Res.Data = query;
                Res.ResultCount = query.Count;
                return Ok(Res);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


        [AllowAnonymous]
        [HttpPost("SendContacts")]
        public async Task<ApiResult> SendContacts(ContactsDto dto, CancellationToken cancellationToken)
        {
            try
            {
                Contacts model = new Contacts();
                model.FullName = dto.FullName;
                model.EmailAddress = dto.EmailAddress;
                model.PhoneNumber = dto.PhoneNumber;
                model.Description = dto.Description;

                await _ContactsRepository.AddAsync(model, cancellationToken);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [AllowAnonymous]
        [HttpPost("SendCollaborationRequests")]
        public async Task<ApiResult> SendCollaborationRequests(CollaborationRequestsDto dto, CancellationToken cancellationToken)
        {
            try
            {
                CollaborationRequests model = new CollaborationRequests();
                model.FullName = dto.FullName;
                model.EmailAddress = dto.EmailAddress;
                model.PhoneNumber = dto.PhoneNumber;
                model.Description = dto.Description;

                await _CollaborationRequestsRepository.AddAsync(model, cancellationToken);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [AllowAnonymous]
        [HttpPost("SendRequest")]
        public async Task<ApiResult> SendRequest(SendRequestDto dto, CancellationToken cancellationToken)
        {
            try
            {
                Request model = new Request();
                model.FullName = dto.FullName;
                model.EmailAddress = dto.EmailAddress;
                model.PhoneNumber = dto.PhoneNumber;
                model.Subject = dto.Subject;
                model.Description = dto.Description;

                await _RequestRepository.AddAsync(model, cancellationToken);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [AllowAnonymous]
        [HttpPost("FilterCountry")]
        public async Task<ApiResult<ResPagination<CountryDto>>> FilterCountry(CountrySearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<CountryDto> Res = new ResPagination<CountryDto>();

                var query = _CountryRepository.TableNoTracking.ProjectTo<CountryDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (string.IsNullOrWhiteSpace(searchModel.Symbol) || w.Symbol.Contains(searchModel.Symbol))
                        && (string.IsNullOrWhiteSpace(searchModel.Title) || w.Title.Contains(searchModel.Title))
                    );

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

        [AllowAnonymous]
        [HttpPost("FilterCity")]
        public async Task<ApiResult<ResPagination<CityFilterDto>>> FilterCity(CitySearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<CityFilterDto> Res = new ResPagination<CityFilterDto>();

                var query = _CityRepository.TableNoTracking.ProjectTo<CityFilterDto>(_mapper.ConfigurationProvider)
                    .Where(w =>
                        (searchModel.Id == null || searchModel.Id == 0 || w.Id == searchModel.Id)
                        && (searchModel.CountryId == null || searchModel.CountryId == 0 || w.CountryId == searchModel.CountryId)
                        && (string.IsNullOrWhiteSpace(searchModel.Symbol) || w.Symbol.Contains(searchModel.Symbol))
                        && (string.IsNullOrWhiteSpace(searchModel.Title) || w.Title.Contains(searchModel.Title))
                    );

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

        [AllowAnonymous]
        [HttpPost("GetCategory")]
        public async Task<ApiResult<ResPagination<ClientCategoryDto>>> GetCategory(ClientBaseNonRegisterDto dto, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<ClientCategoryDto> res = new ResPagination<ClientCategoryDto>();

                var lang = await GetLang(userId, dto.LanguageId, cancellationToken);


                var data = await _CategoryTreeRepository.TableNoTracking.Select(w =>
                new ClientCategoryDto
                {
                    Id = w.Id,
                    CategoryTreeSId = w.CategoryTreeSId,
                    CategoryTitleId = w.CategoryTitleId,
                    CategoryTitleSymbol = w.CategoryTitle.Symbol,
                    CategoryTitleTitle = w.CategoryTitle.Title,
                    CategoryTitleCategoryTranslations = w.CategoryTitle.CategoryTranslations != null ? w.CategoryTitle.CategoryTranslations.Where(e => e.LanguageId == lang).ToList() : new List<CategoryTranslation>()
                }).ToListAsync(cancellationToken);

                res.Data = data ?? new List<ClientCategoryDto>();
                res.ResultCount = data?.Count ?? 0;
                return Ok(res);
            }
            catch (System.Exception e)
            {

                return BadRequest(e.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("GetBaseText")]
        public async Task<ApiResult<ResPagination<ClientBaseTextDto>>> GetBaseText(ClientBaseNonRegisterDto dto, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<ClientBaseTextDto> res = new ResPagination<ClientBaseTextDto>();

                var lang = await GetLang(userId, dto.LanguageId, cancellationToken);


                var data = await _BaseTextRepository.TableNoTracking.Select(w =>
                new ClientBaseTextDto
                {
                    Id = w.Id,
                    Text = w.Text,
                    BaseTextTranslations = w.BaseTextTranslations != null ? w.BaseTextTranslations.Where(e => e.LanguageId == lang).ToList() : new List<BaseTextTranslation>()
                }).ToListAsync(cancellationToken);

                res.Data = data ?? new List<ClientBaseTextDto>();
                res.ResultCount = data?.Count ?? 0;
                return Ok(res);
            }
            catch (System.Exception e)
            {

                return BadRequest(e.Message);
            }
        }


        [AllowAnonymous]
        [HttpPost("GetPoemsByCategory")]
        public async Task<ApiResult<ResPagination<ClientGetPoemsByDto>>> GetPoemsByCategory(ClientGetPoemsByCategoryEnterDto dto, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<ClientGetPoemsByDto> res = new ResPagination<ClientGetPoemsByDto>();

                var lang = await GetLang(userId, dto.LanguageId, cancellationToken);

                var query = _PoemRepository.TableNoTracking
                    .Where(w => w.CategoryTreeId == dto.CategoryId)
                    .Select(w => new ClientGetPoemsByDto
                    {
                        Id = w.Id,
                        Show = w.Show,
                        Subject = w.Subject,
                        Description = w.Description,
                        IsOffer = w.IsOffer,
                        AuthorId = w.AuthorId,
                        AuthorLinkImage = w.Author.LinkImage,
                        AuthorFullName = w.Author.FullName,
                        AuthorBiography = w.Author.Biography,
                        BaseLanguageId = w.BaseLanguageId,
                        BaseLanguageSymbol = w.BaseLanguage.Symbol,
                        BaseLanguageFormat = w.BaseLanguage.Format,
                        BaseLanguageTitle = w.BaseLanguage.Title,
                        CategoryTreeId = w.CategoryTreeId,
                        CategoryTreeCategoryTitleTitle = w.CategoryTree.CategoryTitle.Title,
                        PoemTranslations = (lang > 0 && w.PoemTranslations != null)
                            ? w.PoemTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<PoemTranslation>(),
                        AuthorAuthorTranslations = (lang > 0 && w.Author.AuthorTranslations != null)
                            ? w.Author.AuthorTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<AuthorTranslation>(),
                        CategoryTreeCategoryTitleCategoryTranslations = (lang > 0 && w.CategoryTree.CategoryTitle.CategoryTranslations != null)
                            ? w.CategoryTree.CategoryTitle.CategoryTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<CategoryTranslation>()
                    });


                if (dto.Pagination?.PageNumber > 0 && dto.Pagination.PageSize > 0)
                {
                    query = query.Skip((dto.Pagination.PageNumber - 1) * dto.Pagination.PageSize)
                                 .Take(dto.Pagination.PageSize);
                }

                res.Data = await query.ToListAsync(cancellationToken);

                return Ok(res);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("GetPoemsTrend")]
        public async Task<ApiResult<ResPagination<ClientGetPoemsByDto>>> GetPoemsTrend(ClientBaseNonRegisterDto dto, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<ClientGetPoemsByDto> res = new ResPagination<ClientGetPoemsByDto>();

                var lang = await GetLang(userId, dto.LanguageId, cancellationToken);

                var query = _PoemRepository.TableNoTracking.OrderByDescending(w => w.Show).Select(w =>
                new ClientGetPoemsByDto
                {
                    Id = w.Id,
                    Show = w.Show,
                    Subject = w.Subject,
                    Description = w.Description,
                    IsOffer = w.IsOffer,
                    AuthorId = w.AuthorId,
                    AuthorLinkImage = w.Author.LinkImage,
                    AuthorFullName = w.Author.FullName,
                    AuthorBiography = w.Author.Biography,
                    BaseLanguageId = w.BaseLanguageId,
                    BaseLanguageSymbol = w.BaseLanguage.Symbol,
                    BaseLanguageFormat = w.BaseLanguage.Format,
                    BaseLanguageTitle = w.BaseLanguage.Title,
                    CategoryTreeId = w.CategoryTreeId,
                    CategoryTreeCategoryTitleTitle = w.CategoryTree.CategoryTitle.Title,
                    PoemTranslations = (lang > 0 && w.PoemTranslations != null)
                            ? w.PoemTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<PoemTranslation>(),
                    AuthorAuthorTranslations = (lang > 0 && w.Author.AuthorTranslations != null)
                            ? w.Author.AuthorTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<AuthorTranslation>(),
                    CategoryTreeCategoryTitleCategoryTranslations = (lang > 0 && w.CategoryTree.CategoryTitle.CategoryTranslations != null)
                            ? w.CategoryTree.CategoryTitle.CategoryTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<CategoryTranslation>()
                });

                res.ResultCount = await query.CountAsync(cancellationToken);

                if (dto.Pagination?.PageNumber > 0 && dto.Pagination.PageSize > 0)
                {
                    query = query.Skip((dto.Pagination.PageNumber - 1) * dto.Pagination.PageSize)
                                 .Take(dto.Pagination.PageSize);
                }

                res.Data = await query.ToListAsync(cancellationToken);

                return Ok(res);
            }
            catch (System.Exception e)
            {

                return BadRequest(e.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("GetPoemsNew")]
        public async Task<ApiResult<ResPagination<ClientGetPoemsByDto>>> GetPoemsNew(ClientBaseNonRegisterDto dto, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<ClientGetPoemsByDto> res = new ResPagination<ClientGetPoemsByDto>();

                var lang = await GetLang(userId, dto.LanguageId, cancellationToken);

                var query = _PoemRepository.TableNoTracking.OrderByDescending(w => w.CreateDate).Select(w =>
                new ClientGetPoemsByDto
                {
                    Id = w.Id,
                    Show = w.Show,
                    Subject = w.Subject,
                    Description = w.Description,
                    IsOffer = w.IsOffer,
                    AuthorId = w.AuthorId,
                    AuthorLinkImage = w.Author.LinkImage,
                    AuthorFullName = w.Author.FullName,
                    AuthorBiography = w.Author.Biography,
                    BaseLanguageId = w.BaseLanguageId,
                    BaseLanguageSymbol = w.BaseLanguage.Symbol,
                    BaseLanguageFormat = w.BaseLanguage.Format,
                    BaseLanguageTitle = w.BaseLanguage.Title,
                    CategoryTreeId = w.CategoryTreeId,
                    CategoryTreeCategoryTitleTitle = w.CategoryTree.CategoryTitle.Title,
                    PoemTranslations = (lang > 0 && w.PoemTranslations != null)
                            ? w.PoemTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<PoemTranslation>(),
                    AuthorAuthorTranslations = (lang > 0 && w.Author.AuthorTranslations != null)
                            ? w.Author.AuthorTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<AuthorTranslation>(),
                    CategoryTreeCategoryTitleCategoryTranslations = (lang > 0 && w.CategoryTree.CategoryTitle.CategoryTranslations != null)
                            ? w.CategoryTree.CategoryTitle.CategoryTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<CategoryTranslation>()
                });

                res.ResultCount = await query.CountAsync(cancellationToken);

                if (dto.Pagination?.PageNumber > 0 && dto.Pagination.PageSize > 0)
                {
                    query = query.Skip((dto.Pagination.PageNumber - 1) * dto.Pagination.PageSize)
                                 .Take(dto.Pagination.PageSize);
                }

                res.Data = await query.ToListAsync(cancellationToken);

                return Ok(res);
            }
            catch (System.Exception e)
            {

                return BadRequest(e.Message);
            }
        }


        [AllowAnonymous]
        [HttpPost("GetPoemsOffer")]
        public async Task<ApiResult<ResPagination<ClientGetPoemsByDto>>> GetPoemsOffer(ClientBaseNonRegisterDto dto, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<ClientGetPoemsByDto> res = new ResPagination<ClientGetPoemsByDto>();

                var lang = await GetLang(userId, dto.LanguageId, cancellationToken);

                var query = _PoemRepository.TableNoTracking.Where(w => w.IsOffer == true).Select(w =>
                new ClientGetPoemsByDto
                {
                    Id = w.Id,
                    Show = w.Show,
                    Subject = w.Subject,
                    Description = w.Description,
                    IsOffer = w.IsOffer,
                    AuthorId = w.AuthorId,
                    AuthorLinkImage = w.Author.LinkImage,
                    AuthorFullName = w.Author.FullName,
                    AuthorBiography = w.Author.Biography,
                    BaseLanguageId = w.BaseLanguageId,
                    BaseLanguageSymbol = w.BaseLanguage.Symbol,
                    BaseLanguageFormat = w.BaseLanguage.Format,
                    BaseLanguageTitle = w.BaseLanguage.Title,
                    CategoryTreeId = w.CategoryTreeId,
                    CategoryTreeCategoryTitleTitle = w.CategoryTree.CategoryTitle.Title,
                    PoemTranslations = (lang > 0 && w.PoemTranslations != null)
                            ? w.PoemTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<PoemTranslation>(),
                    AuthorAuthorTranslations = (lang > 0 && w.Author.AuthorTranslations != null)
                            ? w.Author.AuthorTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<AuthorTranslation>(),
                    CategoryTreeCategoryTitleCategoryTranslations = (lang > 0 && w.CategoryTree.CategoryTitle.CategoryTranslations != null)
                            ? w.CategoryTree.CategoryTitle.CategoryTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<CategoryTranslation>()
                });

                res.ResultCount = await query.CountAsync(cancellationToken);

                if (dto.Pagination?.PageNumber > 0 && dto.Pagination.PageSize > 0)
                {
                    query = query.Skip((dto.Pagination.PageNumber - 1) * dto.Pagination.PageSize)
                                 .Take(dto.Pagination.PageSize);
                }

                res.Data = await query.ToListAsync(cancellationToken);

                return Ok(res);
            }
            catch (System.Exception e)
            {

                return BadRequest(e.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("FilterAuthor")]
        public async Task<ApiResult<ResPagination<ClientFilterAuthorDto>>> FilterAuthor(ClientFilterAuthorEnterDto dto, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<ClientFilterAuthorDto> res = new ResPagination<ClientFilterAuthorDto>();

                var lang = await GetLang(userId, dto.LanguageId, cancellationToken);

                var query = _AuthorRepository.TableNoTracking
                    .Where(w =>
                        (dto.Id == null || dto.Id == 0 || w.Id == dto.Id)
                        && (dto.CountryId == null || dto.CountryId == 0 || w.CountryId == dto.CountryId)
                        && (dto.CityId == null || dto.CityId == 0 || w.CityId == dto.CityId)
                        && (string.IsNullOrWhiteSpace(dto.FullName) || w.FullName.Contains(dto.FullName) || w.AuthorTranslations.Any(w => w.FullName.Contains(dto.FullName)))
                        && (string.IsNullOrWhiteSpace(dto.Biography) || w.Biography.Contains(dto.Biography) || w.AuthorTranslations.Any(w => w.Biography.Contains(dto.Biography)))
                    )
                    .Select(w => new ClientFilterAuthorDto
                    {
                        Id = w.Id,
                        BirthDate = w.BirthDate,
                        DeathDate = w.DeathDate,
                        LinkImage = w.LinkImage,
                        FullName = w.FullName,
                        Biography = w.Biography,
                        CountrySymbol = w.Country.Symbol,
                        CountryTitle = w.Country.Title,
                        CountryId = w.CountryId,
                        CityTitle = w.City.Title,
                        CitySymbol = w.City.Symbol,
                        CityId = w.CityId,
                        AuthorTranslations = (lang > 0 && w.AuthorTranslations != null)
                            ? w.AuthorTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<AuthorTranslation>()

                    });

                res.ResultCount = await query.CountAsync(cancellationToken);

                if (dto.Pagination?.PageNumber > 0 && dto.Pagination.PageSize > 0)
                {
                    query = query.Skip((dto.Pagination.PageNumber - 1) * dto.Pagination.PageSize)
                                 .Take(dto.Pagination.PageSize);
                }

                res.Data = await query.ToListAsync(cancellationToken);

                return Ok(res);

            }
            catch (System.Exception e)
            {

                return BadRequest(e.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("FilterPraiser")]
        public async Task<ApiResult<ResPagination<ClientFilterPraiserDto>>> FilterPraiser(ClientFilterPraiserEnterDto dto, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<ClientFilterPraiserDto> res = new ResPagination<ClientFilterPraiserDto>();

                var lang = await GetLang(userId, dto.LanguageId, cancellationToken);

                var query = _PraiserRepository.TableNoTracking
                    .Where(w =>
                        (dto.Id == null || dto.Id == 0 || w.Id == dto.Id)
                        && (dto.CountryId == null || dto.CountryId == 0 || w.CountryId == dto.CountryId)
                        && (dto.CityId == null || dto.CityId == 0 || w.CityId == dto.CityId)
                        && (string.IsNullOrWhiteSpace(dto.FullName) || w.FullName.Contains(dto.FullName))
                        && (string.IsNullOrWhiteSpace(dto.Biography) || w.Biography.Contains(dto.Biography))
                    ).Select(w => new ClientFilterPraiserDto
                    {
                        Id = w.Id,
                        BirthDate = w.BirthDate,
                        DeathDate = w.DeathDate,
                        LinkImage = w.LinkImage,
                        FullName = w.FullName,
                        Biography = w.Biography,
                        CountrySymbol = w.Country.Symbol,
                        CountryTitle = w.Country.Title,
                        CountryId = w.CountryId,
                        CityTitle = w.City.Title,
                        CitySymbol = w.City.Symbol,
                        CityId = w.CityId,
                        PraiserTranslations = (lang > 0 && w.PraiserTranslations != null)
                            ? w.PraiserTranslations.Where(e => e.LanguageId == lang).ToList()
                            : new List<PraiserTranslation>()


                    });

                res.ResultCount = await query.CountAsync(cancellationToken);

                if (dto.Pagination?.PageNumber > 0 && dto.Pagination.PageSize > 0)
                {
                    query = query.Skip((dto.Pagination.PageNumber - 1) * dto.Pagination.PageSize)
                                 .Take(dto.Pagination.PageSize);
                }

                res.Data = await query.ToListAsync(cancellationToken);

                return Ok(res);

            }
            catch (System.Exception e)
            {

                return BadRequest(e.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("FilterPoem")]
        public async Task<ApiResult<ResPagination<ClientFilterPoemDto>>> FilterPoem(ClientFilterPoemEnterDto dto, CancellationToken cancellationToken)
        {
            try
            {
                ResPagination<ClientFilterPoemDto> res = new ResPagination<ClientFilterPoemDto>();
                List<int> TextTrans = new List<int>();
                var lang = await GetLang(userId, dto.LanguageId, cancellationToken);

                var query = _PoemRepository.TableNoTracking
                    .Where(w =>
                        (TextTrans.Contains(w.Id))
                        ||
                        (dto.Id == null || dto.Id == 0 || w.Id == dto.Id)
                        && (dto.AuthorId == null || dto.AuthorId == 0 || w.AuthorId == dto.AuthorId)
                        && (dto.PraiserId == null || dto.PraiserId == 0 || w.PoemPraisers.Any(r => r.PraiserId == dto.PraiserId))
                        && (dto.BaseLanguageId == null || dto.BaseLanguageId == 0
                            || w.BaseLanguageId == dto.BaseLanguageId
                            || (w.PoemTexts != null && w.PoemTexts.Any(e => e.PoemTextTranslations.Any(t => t.LanguageId == dto.LanguageId))))
                        && (string.IsNullOrWhiteSpace(dto.Description)
                            || w.Description.Contains(dto.Description)
                            || (w.PoemTranslations != null && w.PoemTranslations.Any(e => e.Description.Contains(dto.Description))))
                        && (string.IsNullOrWhiteSpace(dto.Text)
                            || w.PoemTexts.Any(e => e.PoemLines.Contains(dto.Text))
                            || (w.PoemTexts != null && w.PoemTexts.Any(e => e.PoemTextTranslations.Any(r => r.PoemLines.Contains(dto.Text)))))
                        && (string.IsNullOrWhiteSpace(dto.Subject)
                            || w.Subject.Contains(dto.Subject)
                            || (w.PoemTranslations != null && w.PoemTranslations.Any(e => e.Subject.Contains(dto.Subject))))
                        && (dto.CategoryId == null || dto.CategoryId == 0 || w.CategoryTreeId == dto.CategoryId)
                            ).Select(w => new ClientFilterPoemDto
                            {
                                Id = w.Id,
                                Show = w.Show,
                                Subject = w.Subject,
                                Description = w.Description,
                                IsOffer = w.IsOffer,
                                AuthorId = w.AuthorId,
                                AuthorLinkImage = w.Author.LinkImage,
                                AuthorFullName = w.Author.FullName,
                                AuthorBiography = w.Author.Biography,
                                BaseLanguageId = w.BaseLanguageId,
                                BaseLanguageSymbol = w.BaseLanguage.Symbol,
                                BaseLanguageFormat = w.BaseLanguage.Format,
                                BaseLanguageTitle = w.BaseLanguage.Title,
                                CategoryTreeId = w.CategoryTreeId,
                                CategoryTreeCategoryTitleTitle = w.CategoryTree.CategoryTitle.Title,

                                PoemTranslations = w.PoemTranslations != null
                                                ? w.PoemTranslations.Where(e => e.LanguageId == lang).ToList()
                                                : new List<PoemTranslation>(),

                                AuthorAuthorTranslations = w.Author.AuthorTranslations != null
                                                ? w.Author.AuthorTranslations.Where(e => e.LanguageId == lang).ToList()
                                                : new List<AuthorTranslation>(),

                                CategoryTreeCategoryTitleCategoryTranslations = w.CategoryTree.CategoryTitle.CategoryTranslations != null
                                                ? w.CategoryTree.CategoryTitle.CategoryTranslations.Where(e => e.LanguageId == lang).ToList()
                                                : new List<CategoryTranslation>()

                            }).OrderByDescending(w => w.Show).AsQueryable();

                res.ResultCount = await query.CountAsync(cancellationToken);

                if (dto.Pagination?.PageNumber > 0 && dto.Pagination.PageSize > 0)
                {
                    query = query.Skip((dto.Pagination.PageNumber - 1) * dto.Pagination.PageSize)
                                 .Take(dto.Pagination.PageSize);
                }

                res.Data = await query.ToListAsync(cancellationToken);

                return Ok(res);

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("GetPoem")]
        public async Task<ApiResult<ClientGetPoemDto>> GetPoem(ClientGetPoemEnterDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var check = await _PoemRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (check == null)
                {
                    return BadRequest("Poem not found");
                }

                check.Show = check.Show + 1;
                await _PoemRepository.UpdateAsync(check, cancellationToken);


                var lang = await GetLang(userId, dto.LanguageId, cancellationToken);
                var res = await _PoemRepository.TableNoTracking.Where(w => w.Id == dto.Id).ProjectTo<ClientGetPoemDto>(_mapper.ConfigurationProvider).FirstOrDefaultAsync(cancellationToken);

                res.PoemTranslation = await _PoemTranslationRepository.TableNoTracking.Where(w => w.LanguageId == lang && w.PoemId == res.Id).FirstOrDefaultAsync(cancellationToken);
                res.AuthorTranslation = await _AuthorTranslationRepository.TableNoTracking.Where(w => w.LanguageId == lang && w.AuthorId == res.AuthorId).FirstOrDefaultAsync(cancellationToken);
                res.CategoryTranslation = await _CategoryTranslationRepository.TableNoTracking.Where(w => w.LanguageId == lang && w.CategoryTitleId == res.CategoryTreeCategoryTitleId).FirstOrDefaultAsync(cancellationToken);
                res.PoemText = await _PoemTextRepository.TableNoTracking.Where(w => w.PoemId == res.Id).OrderBy(r => r.Order).ToListAsync(cancellationToken);
                res.PoemTextTranslation = await _PoemTextTranslationRepository.TableNoTracking.Where(w => w.PoemText.PoemId == res.Id && w.LanguageId == lang).OrderBy(r => r.PoemText.Order).ToListAsync(cancellationToken);
                res.Praiser = await _PraiserRepository.TableNoTracking.Where(w => w.PoemPraisers.Any(e => e.PoemId == res.Id)).ToListAsync(cancellationToken);
                res.PraiserTranslation = await _PraiserTranslationRepository.TableNoTracking.Where(w => w.Praiser.PoemPraisers.Any(e => e.PoemId == res.Id && w.LanguageId == lang)).ToListAsync(cancellationToken);
                res.Links = await _LinksRepository.TableNoTracking.Where(w => w.PoemId == res.Id).ToListAsync(cancellationToken);
                res.Langu = await _PoemTextTranslationRepository.TableNoTracking.Where(w => w.PoemText.PoemId == res.Id).GroupBy(w => w.LanguageId).Select(r => new ClientGetPoemLanguDto
                {
                    LangId = r.Key,
                    Lang = r.FirstOrDefault().Language.Title
                }).ToListAsync(cancellationToken);

                return Ok(res);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("GetPoemTran")]
        public async Task<ApiResult<ResPagination<ClientGetPoemTranDto>>> GetPoemTran(ClientGetPoemEnterDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var chekPoem = await _PoemRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (chekPoem == null)
                {
                    return BadRequest("Poem not found");
                }
                var lang = await GetLang(userId, dto.LanguageId, cancellationToken);


                ResPagination<ClientGetPoemTranDto> res = new ResPagination<ClientGetPoemTranDto>();

                var data = await _PoemTextTranslationRepository.TableNoTracking.Where(w => w.PoemText.PoemId == dto.Id && w.LanguageId == dto.LanguageId).ProjectTo<ClientGetPoemTranDto>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);
                res.Data = data;
                res.ResultCount = data.Count;
                return Ok(res);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}
