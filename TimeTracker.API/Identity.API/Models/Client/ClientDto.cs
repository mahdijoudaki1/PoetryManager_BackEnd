
using System.Collections.Generic;
using System;
using Entities;
using WebFramework.Api;
using Microsoft.AspNetCore.Http;

namespace GVEX.API.Models.Client
{
    public class SendRequestDto
    {
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNumber { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
    }

    public class ClientBaseNonRegisterDto
    {
        public int? LanguageId { get; set; }
        public Pagination? Pagination { get; set; }
    }
    public class ClientCategoryDto : BaseDto<ClientCategoryDto, CategoryTree, int>
    {
        public int? CategoryTreeSId { get; set; }
        public int CategoryTitleId { get; set; }
        public string CategoryTitleSymbol { get; set; }
        public string CategoryTitleTitle { get; set; }
        public ICollection<CategoryTranslation> CategoryTitleCategoryTranslations { get; set; }

    }
    public class ClientBaseTextDto : BaseDto<ClientBaseTextDto, BaseText, int>
    {
        public string Text { get; set; }
        public ICollection<BaseTextTranslation> BaseTextTranslations { get; set; }


    }
    public class ClientGetPoemsByDto : BaseDto<ClientGetPoemsByDto, Poem, int>
    {
        public int Show { get; set; }

        public string Subject { get; set; }
        public string Description { get; set; }
        public bool IsOffer { get; set; }

        public int AuthorId { get; set; }
        public string AuthorLinkImage { get; set; }
        public string AuthorFullName { get; set; }
        public string AuthorBiography { get; set; }

        public int BaseLanguageId { get; set; }
        public string BaseLanguageSymbol { get; set; }
        public string BaseLanguageFormat { get; set; }
        public string BaseLanguageTitle { get; set; }

        public int CategoryTreeId { get; set; }
        public string CategoryTreeCategoryTitleTitle { get; set; }
        public ICollection<PoemTranslation> PoemTranslations { get; set; }
        public ICollection<AuthorTranslation> AuthorAuthorTranslations { get; set; }
        public ICollection<CategoryTranslation> CategoryTreeCategoryTitleCategoryTranslations { get; set; }

    }
    public class ClientGetPoemsByCategoryEnterDto : ClientBaseNonRegisterDto
    {
        public int CategoryId { get; set; }

    }
    public class ClientLanguageDto : BaseDto<ClientLanguageDto, Language, int>
    {
        public string Symbol { get; set; }
        public string Title { get; set; }
        public string Format { get; set; }
        public bool IsOffer { get; set; }
    }
    public class ClientFilterAuthorEnterDto : ClientBaseNonRegisterDto
    {
        public int? Id { get; set; }
        public string FullName { get; set; }
        public string Biography { get; set; }
        public int? CountryId { get; set; }
        public int? CityId { get; set; }

    }
    public class ClientFilterAuthorDto : BaseDto<ClientFilterAuthorDto, Author, int>
    {
        public DateTime? BirthDate { get; set; }
        public DateTime? DeathDate { get; set; }
        public string LinkImage { get; set; }
        public string FullName { get; set; }
        public string Biography { get; set; }
        public string CountrySymbol { get; set; }
        public string CountryTitle { get; set; }

        public int? CountryId { get; set; }
        public string CitySymbol { get; set; }
        public string CityTitle { get; set; }

        public int? CityId { get; set; }

        public ICollection<AuthorTranslation> AuthorTranslations { get; set; }

    }
    public class ClientFilterPraiserEnterDto : ClientBaseNonRegisterDto
    {
        public int? Id { get; set; }
        public string FullName { get; set; }
        public string Biography { get; set; }
        public int? CountryId { get; set; }
        public int? CityId { get; set; }

    }
    public class ClientFilterPraiserDto : BaseDto<ClientFilterPraiserDto, Praiser, int>
    {
        public DateTime? BirthDate { get; set; }
        public DateTime? DeathDate { get; set; }
        public string LinkImage { get; set; }
        public string FullName { get; set; }
        public string Biography { get; set; }
        public string CountrySymbol { get; set; }
        public string CountryTitle { get; set; }

        public int? CountryId { get; set; }
        public string CitySymbol { get; set; }
        public string CityTitle { get; set; }

        public int? CityId { get; set; }

        public ICollection<PraiserTranslation> PraiserTranslations { get; set; }

    }
    public class ClientFilterPoemEnterDto : ClientBaseNonRegisterDto
    {
        public int? Id { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public int? BaseLanguageId { get; set; }
        public int? CategoryId { get; set; }
        public int? AuthorId { get; set; }
        public int? PraiserId { get; set; }
        public string Text { get; set; }

    }
    public class ClientFilterPoemDto : BaseDto<ClientFilterPoemDto, Poem, int>
    {
        public int Show { get; set; }

        public string Subject { get; set; }
        public string Description { get; set; }
        public bool IsOffer { get; set; }

        public int AuthorId { get; set; }
        public string AuthorLinkImage { get; set; }
        public string AuthorFullName { get; set; }
        public string AuthorBiography { get; set; }

        public int BaseLanguageId { get; set; }
        public string BaseLanguageSymbol { get; set; }
        public string BaseLanguageFormat { get; set; }
        public string BaseLanguageTitle { get; set; }

        public int CategoryTreeId { get; set; }
        public string CategoryTreeCategoryTitleTitle { get; set; }
        public ICollection<PoemTranslation> PoemTranslations { get; set; }
        public ICollection<AuthorTranslation> AuthorAuthorTranslations { get; set; }
        public ICollection<CategoryTranslation> CategoryTreeCategoryTitleCategoryTranslations { get; set; }
    }
    public class ClientGetPoemEnterDto : ClientBaseNonRegisterDto
    {
        public int Id { get; set; }
        public int LanguageId { get; set; }
    }
    public class ClientGetPoemDto : BaseDto<ClientGetPoemDto, Poem, int>
    {
        public int Show { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public bool IsOffer { get; set; }

        public int AuthorId { get; set; }
        public string AuthorLinkImage { get; set; }
        public string AuthorFullName { get; set; }
        public string AuthorBiography { get; set; }
        public DateTime? AuthorBirthDate { get; set; }
        public DateTime? AuthorDeathDate { get; set; }
        public int? AuthorCountryId { get; set; }
        public string AuthorCountrySymbol { get; set; }
        public string AuthorCountryTitle { get; set; }
        public int? AuthorCityId { get; set; }
        public string AuthorCitySymbol { get; set; }
        public string AuthorCityTitle { get; set; }

        public int BaseLanguageId { get; set; }
        public string BaseLanguageSymbol { get; set; }
        public string BaseLanguageFormat { get; set; }
        public string BaseLanguageTitle { get; set; }

        public int CategoryTreeId { get; set; }
        public int CategoryTreeCategoryTitleId { get; set; }

        public string CategoryTreeCategoryTitleTitle { get; set; }

        public AuthorTranslation AuthorTranslation { get; set; }
        public CategoryTranslation CategoryTranslation { get; set; }
        public ICollection<PoemText> PoemText { get; set; }
        public ICollection<PoemTextTranslation> PoemTextTranslation { get; set; }
        public PoemTranslation PoemTranslation { get; set; }
        public ICollection<Links> Links { get; set; }
        public ICollection<Praiser> Praiser { get; set; }
        public ICollection<PraiserTranslation> PraiserTranslation { get; set; }
        public List<ClientGetPoemLanguDto> Langu { get; set; }
    }

    public class ClientGetPoemLanguDto
    {
        public int LangId { get; set; }
        public string Lang { get; set; }

    }
    public class ClientGetPoemTranDto : BaseDto<ClientGetPoemTranDto, PoemTextTranslation, int>
    {
        public string PoemLines { get; set; }
        public int PoemTextId { get; set; }

    }
}
