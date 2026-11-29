using Lexlume.Domain.Entities.Application;
using Lexlume.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lexlume.Infrastructure;

public class UserActivityLogger(IDatabaseContext db) : IUserActivityLogger
{
    public async Task LogDailyAsync(long userId, CancellationToken cancellationToken = default)

    {
        var today = DateTime.UtcNow.Date;

        if (await db.UserActivityLogs.AnyAsync(_ => _.UserId == userId && _.RecordDate.Date == today, cancellationToken))
            return;

        var activity = new UserActivityLog { UserId = userId };

        await db.UserActivityLogs.AddAsync(activity, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);
    }
}