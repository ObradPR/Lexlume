using Lexlume.Domain.Entities._Base;
using Lexlume.Domain.Entities._Base.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lexlume.Domain.Entities.Application;

public class UserActivityLog : BaseDomain<long>, ILoggerEntity
{
    public long UserId { get; set; }

    public DateTime RecordDate { get; set; }

    //
    // Relationships
    //

    #region Relationships

    [ForeignKey(nameof(UserId))]
    public virtual User User { get; set; }

    #endregion Relationships
}