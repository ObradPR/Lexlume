using Lexlume.Domain.Entities._Base;
using Lexlume.Domain.Entities._Base.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lexlume.Domain.Entities.Application;

public class GermanVocabulary : BaseAuditedDomain<long>, IConfigurableEntity
{
    public string Article { get; set; }

    //
    // Relationships
    //

    #region Relationships

    [ForeignKey(nameof(Id))]
    public virtual Vocabulary Vocabulary { get; set; }

    #endregion Relationships

    //
    // Configuration
    //

    public void Configure(ModelBuilder builder)
    {
        builder.Entity<GermanVocabulary>(_ =>
        {
            _.Property(_ => _.Article).HasMaxLength(GermanVocabulary.ARTICLE_MAX_LENGTH).IsRequired();
        });
    }

    //
    // Constants
    //

    public const int ARTICLE_MAX_LENGTH = 3;
}