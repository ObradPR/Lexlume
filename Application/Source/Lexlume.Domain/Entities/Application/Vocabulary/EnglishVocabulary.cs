using Lexlume.Domain.Entities._Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lexlume.Domain.Entities.Application;

public class EnglishVocabulary : BaseAuditedDomain<long>
{
    //
    // Relationships
    //

    #region Relationships

    [ForeignKey(nameof(Id))]
    public virtual Vocabulary Vocabulary { get; set; }

    #endregion Relationships
}