using System.Security.Claims;
using MediCare.Core.Interfaces;

namespace MediCare.Web.Services;

public class TenantContext : ITenantContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private int? _overrideTenantId;

    public TenantContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int? CurrentTenantId
    {
        get
        {
            if (_overrideTenantId.HasValue)
            {
                return _overrideTenantId;
            }

            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
            {
                return null;
            }

            // 1. Check if SuperAdmin / Admin has selected a tenant in session
            var sessionTenantId = httpContext.Session.GetInt32("ActiveTenantId");
            if (sessionTenantId.HasValue)
            {
                return sessionTenantId.Value;
            }

            // 2. Check query string ?tenantId=...
            if (httpContext.Request.Query.TryGetValue("tenantId", out var queryVal) && 
                int.TryParse(queryVal, out int queryTenantId))
            {
                return queryTenantId;
            }

            // 3. Check logged-in user claims
            var user = httpContext.User;
            if (user?.Identity?.IsAuthenticated == true)
            {
                var claim = user.FindFirst("TenantId");
                if (claim != null && int.TryParse(claim.Value, out int userTenantId))
                {
                    return userTenantId;
                }
            }

            return null;
        }
    }

    public void SetTenantId(int? tenantId)
    {
        _overrideTenantId = tenantId;
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            if (tenantId.HasValue)
            {
                httpContext.Session.SetInt32("ActiveTenantId", tenantId.Value);
            }
            else
            {
                httpContext.Session.Remove("ActiveTenantId");
            }
        }
    }
}
