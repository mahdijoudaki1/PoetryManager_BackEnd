using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class AuthorTranslationDto : BaseDto<AuthorTranslationDto, AuthorTranslation>
    {
        public string FullName { get; set; }
        public string Biography { get; set; }
        public int AuthorId { get; set; }
        public int LanguageId { get; set; }
    }
    public class AuthorTranslationFilterDto : BaseDto<AuthorTranslationFilterDto, AuthorTranslation>
    {
        public string FullName { get; set; }
        public string Biography { get; set; }
        public int AuthorId { get; set; }
        public int LanguageId { get; set; }
        public string LanguageSymbol { get; set; }
        public string LanguageFormat { get; set; }
        public string LanguageTitle { get; set; }
        public DateTime? AuthorBirthDate { get; set; }
        public DateTime? AuthorDeathDate { get; set; }
        public string AuthorLinkImage { get; set; }
        public string AuthorFullName { get; set; }
        public string AuthorBiography { get; set; }
        public string AuthorCountrySymbol { get; set; }
        public string AuthorCountryTitle { get; set; }
        public int? AuthorCountryId { get; set; }
        public string AuthorCitySymbol { get; set; }
        public string AuthorCityTitle { get; set; }
        public int? AuthorCityId { get; set; }
    }
    public class AuthorTranslationSearchModel
    {
        public Pagination? Pagination { get; set; }
        public string FullName { get; set; }
        public string Biography { get; set; }
        public int? AuthorId { get; set; }
        public int? LanguageId { get; set; }
        public int? Id { get; set; }
    }
}
