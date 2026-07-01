using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class CollaborationRequestsDto : BaseDto<CollaborationRequestsDto, CollaborationRequests>
    {
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNumber { get; set; }
        public string Description { get; set; }

    }   
    public class CollaborationRequestsSearchDto 
    {
        public Pagination? Pagination { get; set; }
        public int? Id{ get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNumber { get; set; }
        public string Description { get; set; }

    }
}
