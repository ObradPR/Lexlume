using Lexlume.Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Lexlume.Web.Api.Middlewares;

public class UserActivityMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IIdentityUser identityUser, IUserActivityLogger activityLogger, IMemoryCache memoryCache)
    {
        if (identityUser.IsAuthenticated)
        {
            var today = DateTime.UtcNow.Date;
            var cacheKey = $"UserActivity_{identityUser.Id}_{today:yyyyMMdd}";

            if (!memoryCache.TryGetValue(cacheKey, out _))
            {
                await activityLogger.LogDailyAsync(identityUser.Id, context.RequestAborted);

                memoryCache.Set(cacheKey, true, new MemoryCacheEntryOptions { AbsoluteExpiration = today.AddDays(1) });
            }
        }

        await next(context);
    }
}