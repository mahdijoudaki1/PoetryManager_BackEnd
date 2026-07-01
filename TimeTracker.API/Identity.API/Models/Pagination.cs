using GVEX.API.Models.Admin;
using System.Collections.Generic;

namespace GVEX.API.Models
{
    public class Pagination
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
    public class ResPagination<T>
    {
        public List<T> Data { get; set; }
        public long? ResultCount { get; set; }
    }
}
