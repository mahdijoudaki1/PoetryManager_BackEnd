using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class PoemDto : BaseDto<PoemDto, Poem>
    {
        public DateTime? CreatedAt { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public int AuthorId { get; set; }
        public int BaseLanguageId { get; set; }
        public int CategoryTreeId { get; set; }
    }
    public class SetPraiserDto
    {
        public int PoemId { get; set; }
        public List<int> PraiserId { get; set; }
    }
    public class PoemFilterDto : BaseDto<PoemFilterDto, Poem>
    {
        public DateTime? CreatedAt { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }

        public DateTime? AuthorBirthDate { get; set; }
        public DateTime? AuthorDeathDate { get; set; }
        public string AuthorLinkImage { get; set; }
        public string AuthorFullName { get; set; }
        public string AuthorBiography { get; set; }
        public bool IsOffer { get; set; }

        public int? AuthorCountryId { get; set; }
        public int? AuthorCityId { get; set; }
        public int AuthorId { get; set; }
        public string BaseLanguageSymbol { get; set; }
        public string BaseLanguageFormat { get; set; }
        public string BaseLanguageTitle { get; set; }
        public int BaseLanguageId { get; set; }
        public int CategoryTreeId { get; set; }
        public string CategoryTreeCategoryTitleSymbol { get; set; }
        public string CategoryTreeCategoryTitleTitle { get; set; }
        public string FullTree { get; set; }
    }
    public class GetPraiserDto : BaseDto<GetPraiserDto, PoemPraiser>
    {
        public int PoemId { get; set; }
        public int PraiserId { get; set; }
    }
    public class PoemSearchModel
    {
        public bool? IsAllTrans { get; set; }
        public Pagination? Pagination { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public int? AuthorId { get; set; }
        public int? BaseLanguageId { get; set; }
        public int? Id { get; set; }
        public bool? IsOffer { get; set; }

    }
}
