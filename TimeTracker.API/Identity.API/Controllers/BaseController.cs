using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Security.Claims;
using WebFramework.Filters;



namespace GVEX.API.Controllers
{
    [ApiController]
    //[AllowAnonymous]
    [ApiResultFilter]
    [Route("IS/api/v{version:apiVersion}/[controller]")]// api/v1/[controller]
    public class BaseController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        protected int userId;
        protected string userName;
        public BaseController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            var a = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);
            if (a != null)
            {
                userId = Convert.ToInt32(a.Value);
                userName = _httpContextAccessor.HttpContext.User.Identities.FirstOrDefault().Name;

            }
        }
    }
}
