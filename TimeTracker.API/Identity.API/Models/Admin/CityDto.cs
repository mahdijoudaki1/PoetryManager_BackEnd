using Entities;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class CityDto : BaseDto<CityDto, City>
    {
        public string Symbol { get; set; }
        public string Title { get; set; }
        public int CountryId { get; set; }
    }
    public class CityFilterDto : BaseDto<CityFilterDto, City>
    {
        public string Symbol { get; set; }
        public string Title { get; set; }
        public int? CountryId { get; set; }
        public string CountrySymbol { get; set; }
        public string CountryTitle { get; set; }

    }

    public class CitySearchModel
    {
        public Pagination? Pagination { get; set; }
        public string Symbol { get; set; }
        public string Title { get; set; }
        public int? CountryId { get; set; }
        public int? Id { get; set; }
    }
}
