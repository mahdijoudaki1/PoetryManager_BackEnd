using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class PraiserTranslationDto : BaseDto<PraiserTranslationDto, PraiserTranslation>
    {
        public string FullName { get; set; }
        public string Biography { get; set; }
        public int PraiserId { get; set; }
        public int LanguageId { get; set; }
    }
    public class PraiserTranslationFilterDto : BaseDto<PraiserTranslationFilterDto, PraiserTranslation>
    {
        public string FullName { get; set; }
        public string Biography { get; set; }
        public int PraiserId { get; set; }
        public int LanguageId { get; set; }
        public string LanguageSymbol { get; set; }
        public string LanguageFormat { get; set; }
        public string LanguageTitle { get; set; }
        public DateTime? PraiserBirthDate { get; set; }
        public DateTime? PraiserDeathDate { get; set; }
        public string PraiserLinkImage { get; set; }
        public string PraiserFullName { get; set; }
        public string PraiserBiography { get; set; }
        public string PraiserCountrySymbol { get; set; }
        public string PraiserCountryTitle { get; set; }
        public int? PraiserCountryId { get; set; }
        public string PraiserCitySymbol { get; set; }
        public string PraiserCityTitle { get; set; }
        public int? PraiserCityId { get; set; }
    }
    public class PraiserTranslationSearchModel
    {
        public Pagination? Pagination { get; set; }
        public string FullName { get; set; }
        public string Biography { get; set; }
        public int? PraiserId { get; set; }
        public int? LanguageId { get; set; }
        public int? Id { get; set; }
    }
}
