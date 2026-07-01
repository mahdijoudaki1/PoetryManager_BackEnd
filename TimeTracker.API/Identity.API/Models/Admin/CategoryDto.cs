using Entities;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class CategoryDto : BaseDto<CategoryDto, CategoryTitle>
    {
        public string Symbol { get; set; }
        public string Title { get; set; }
    }
    public class CategoryFilterDto : BaseDto<CategoryFilterDto, CategoryTitle>
    {
        public string Symbol { get; set; }
        public string Title { get; set; }

    }

    public class CategorySearchModel
    {
        public Pagination? Pagination { get; set; }
        public string Symbol { get; set; }
        public string Title { get; set; }
        public int? Id { get; set; }
    }
}
