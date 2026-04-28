using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using Usermanagement.API.Data;
using Usermanagement.API.Models;
public class PermissionAttribute : Attribute, IAuthorizationFilter
{
    private readonly string _permission;

    public PermissionAttribute(string permission)
    {
        _permission = permission;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var db = context.HttpContext.RequestServices.GetService<AppDbContext>();

        var role = context.HttpContext.User.Claims
            .FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
        {
            context.Result = new ForbidResult();
        }
    }
}