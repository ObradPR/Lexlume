using AutoMapper;
using Lexlume.Application.Dtos.Vocabulary;
using Lexlume.Common.Extensions;
using Lexlume.Domain._Grid;
using Lexlume.Domain.Common;
using Lexlume.Domain.Entities.Application;
using Lexlume.Domain.Extensions;
using Lexlume.Domain.Interfaces;
using Lexlume.Domain.Searches;
using MediatR;
using System.Linq.Expressions;

namespace Lexlume.Application.BusinessLogic.Vocabularies.German.Queries;

public class GermanAdminSearchVocabularyQuery(VocabularySearchOptions options) : IRequest<ResponseWrapper<PagingResult<GermanVocabularyDto>>>
{
    public VocabularySearchOptions Options { get; set; } = options;

    public class GermanAdminSearchVocabularyQueryHandler(IDatabaseContext db, IMapper mapper) : IRequestHandler<GermanAdminSearchVocabularyQuery, ResponseWrapper<PagingResult<GermanVocabularyDto>>>
    {
        public async Task<ResponseWrapper<PagingResult<GermanVocabularyDto>>> Handle(GermanAdminSearchVocabularyQuery request, CancellationToken cancellationToken)
        {
            var options = request.Options;

            var predicates = new List<Expression<Func<Vocabulary, bool>>>();

            if (options.Id.IsNotNullOrEmpty())
                predicates.Add(_ => _.Id == options.Id);

            if (options.Filter.IsNotNullOrWhiteSpace())
                predicates.Add(_ => _.Word.Contains(options.Filter) || _.GermanVocabulary.Article.Contains(options.Filter));

            if (options.PartOfSpeechId.HasValue)
                predicates.Add(_ => _.PartOfSpeechId == options.PartOfSpeechId.Value);

            if (options.WordTypeId.HasValue)
                predicates.Add(_ => _.WordTypeId == options.WordTypeId.Value);

            if (options.LevelId.HasValue)
                predicates.Add(_ => _.LevelId == options.LevelId.Value);

            var result = await db.Vocabularies.SearchAsync(options, _ => _.Word, false, predicates);

            return new(new()
            {
                Data = mapper.Map<IEnumerable<GermanVocabularyDto>>(result.Data),
                Total = result.Total
            });
        }
    }
}