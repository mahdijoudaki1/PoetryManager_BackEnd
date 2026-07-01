using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class AuthorCrDto : BaseDto<AuthorDto, Author>
    {
        public DateTime? BirthDate { get; set; }
        public DateTime? DeathDate { get; set; }
        public IFormFile Image { get; set; }
        public string FullName { get; set; }
        public string Biography { get; set; }
        public int? CountryId { get; set; }
        public int? CityId { get; set; }
    }

    public class AuthorDto : BaseDto<AuthorDto, Author>
    {
        public DateTime? BirthDate { get; set; }
        public DateTime? DeathDate { get; set; }
        public string LinkImage { get; set; }
        public string FullName { get; set; }
        public string Biography { get; set; }
        public int? CountryId { get; set; }
        public int? CityId { get; set; }
    }
    public class AuthorFilterDto : BaseDto<AuthorFilterDto, Author>
    {
        public DateTime? BirthDate { get; set; }
        public DateTime? DeathDate { get; set; }
        public string LinkImage { get; set; }
        public string FullName { get; set; }
        public string Biography { get; set; }
        public int? CountryId { get; set; }
        public int? CityId { get; set; }
        public string CountrySymbol { get; set; }
        public string CountryTitle { get; set; }
        public string CitySymbol { get; set; }
        public string CityTitle { get; set; }
    }

    public class AuthorSearchModel
    {
        public bool? IsAllTrans { get; set; }
        public Pagination? Pagination { get; set; }
        public string FullName { get; set; }
        public string Biography { get; set; }
        public int? CountryId { get; set; }
        public int? CityId { get; set; }
        public int? Id { get; set; }
    }
}
