using Lexlume.Domain.Entities._Base;
using Lexlume.Domain.Entities._Base.Interfaces;
using Lexlume.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lexlume.Domain.Entities.Application;

public class Vocabulary : BaseAuditedDomain<long>, IConfigurableEntity
{
    public eLanguage LanguageId { get; set; }

    public string Word { get; set; }

    public ePartOfSpeech PartOfSpeechId { get; set; }

    public eWordType WordTypeId { get; set; }

    public long? ParentVocabularyId { get; set; }

    public string Example { get; set; }

    public eCEFRLevel LevelId { get; set; }

    //
    // Relationships
    //

    #region Relationships

    [ForeignKey(nameof(ParentVocabularyId))]
    public virtual Vocabulary ParentVocabulary { get; set; }

    public virtual GermanVocabulary GermanVocabulary { get; set; }

    public virtual EnglishVocabulary EnglishVocabulary { get; set; }

    [InverseProperty(nameof(ParentVocabulary))]
    public virtual ICollection<Vocabulary> ChildVocabularies { get; set; } = [];

    #endregion Relationships

    //
    // Configuration
    //

    public void Configure(ModelBuilder builder)
    {
        builder.Entity<Vocabulary>(_ =>
        {
            _.Property(_ => _.Word).HasMaxLength(Vocabulary.WORD_MAX_LENGTH).IsRequired();
            _.Property(_ => _.Example).HasMaxLength(Vocabulary.EXAMPLE_MAX_LENGTH).IsRequired();
        });
    }

    //
    // Constants
    //

    public const int WORD_MAX_LENGTH = 200;
    public const int EXAMPLE_MAX_LENGTH = 500;
}