using Lexlume.Application.BusinessLogic.Vocabularies.German.Queries;
using Lexlume.Application.Dtos.Vocabulary;
using Lexlume.Domain._Grid;
using Lexlume.Domain.Common;
using Lexlume.Domain.Enums;
using Lexlume.Domain.Searches;
using Lexlume.Web.Api.Attributes;
using Lexlume.Web.Api.Controllers._Base;
using Lexlume.Web.Api.ReinforcedTypings.Generator;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Lexlume.Web.Api.Controllers.Vocabularies;

public class GermanVocabularyController(IMediator mediator) : BaseController(mediator)
{
    // Admin

    [HttpPost]
    [AngularMethod(typeof(ResponseWrapper<PagingResult<GermanVocabularyDto>>))]
    [Authorization(eSystemRole.Admin)]
    public async Task<IActionResult> AdminSearch([FromBody] VocabularySearchOptions options) => Result(await Mediator.Send(new GermanAdminSearchVocabularyQuery(options)));
}