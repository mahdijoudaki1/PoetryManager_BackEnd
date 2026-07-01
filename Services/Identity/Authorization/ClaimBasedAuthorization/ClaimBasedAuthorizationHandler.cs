using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.IdentityHelper;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;


namespace Services
{
    public class ClaimBasedAuthorizationHandler : AuthorizationHandler<ClaimBasedAuthorizationRequirement>
    {
        private readonly SignInManager<User> _signInManager;
        private readonly IClaimBasedAuthorizationUtilities _utilities;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ClaimBasedAuthorizationHandler(SignInManager<User> signInManager, IClaimBasedAuthorizationUtilities utilities, IHttpContextAccessor httpContextAccessor)
        {
            _signInManager = signInManager;
            _utilities = utilities;
            _httpContextAccessor = httpContextAccessor;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ClaimBasedAuthorizationRequirement requirement)
        {
            
            var claimToAuthorize = _utilities.GetClaimToAuthorize(_httpContextAccessor.HttpContext);

            if (string.IsNullOrWhiteSpace(claimToAuthorize))
            {
                //context.Succeed(requirement);
                return Task.CompletedTask;

            }

           // if (!_signInManager.IsSignedIn(context.User)) /*return*/ context.Succeed(requirement);// Task.CompletedTask;
            
            if(context.User.HasClaim(ClaimStore.UserAccess, claimToAuthorize))
                context.Succeed(requirement);
            //context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }
}
