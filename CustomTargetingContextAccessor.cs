using Microsoft.FeatureManagement.FeatureFilters;

public class CustomTargetingContextAccessor
    : ITargetingContextAccessor
{
    private readonly IHttpContextAccessor _httpContextAccessor;


    public CustomTargetingContextAccessor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public ValueTask<TargetingContext> GetContextAsync()
    {
        var user = _httpContextAccessor?.HttpContext?.User;

        return new ValueTask<TargetingContext>(new TargetingContext
        {
            UserId = user?.Identity?.Name,
            Groups = user.IsInRole("Admin") ? new[] { "Admin" } : Array.Empty<string>()
        });
    }
}