namespace Lexlume.Domain.Interfaces;

public interface IUserActivityLogger
{
    Task LogDailyAsync(long userId, CancellationToken cancellationToken = default);
}