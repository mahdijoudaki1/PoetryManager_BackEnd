using Entities;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class CountryDto : BaseDto<CountryDto, Country>
    {
        public string Symbol { get; set; }
        public string Title { get; set; }
    }

    public class CountrySearchModel
    {
        public Pagination? Pagination { get; set; }
        public string Symbol { get; set; }
        public string Title { get; set; }
        public int? Id { get; set; }
    }
}
