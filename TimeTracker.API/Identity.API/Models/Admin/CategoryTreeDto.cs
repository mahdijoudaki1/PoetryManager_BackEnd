using Entities;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class CategoryParentFilterDto : BaseDto<CategoryParentFilterDto, CategoryTree>
    {
        public int? CategoryTreeSId { get; set; }
        public int CategoryTitleId { get; set; }
        public string CategoryTitleSymbol { get; set; }
        public string CategoryTitleTitle { get; set; }
    }
    public class CreateItemTreeDto
    {
        public int? CategoryTreeSId { get; set; }

        public int CategoryTitleId { get; set; }
    }
}
