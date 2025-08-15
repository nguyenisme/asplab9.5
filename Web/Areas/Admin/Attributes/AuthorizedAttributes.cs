using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using Web.Areas.Admin.Extensions;

namespace Web.Areas.Admin.Attributes
{
    public class AuthorizedAttribute : Attribute, IAuthorizationFilter
    {
        public string Code { get; set; } = "";

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var codes = context.HttpContext.Session.GetObject<List<string>>("codes") ?? new List<string>();

            if (codes.Count == 0 || !codes.Contains(Code))
            {
                context.Result = new UnauthorizedResult();
            }
        }
    }
}