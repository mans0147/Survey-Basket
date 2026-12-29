using Asp.Versioning;

namespace Survey_Basket.API.Controllers;

[ApiVersion(1, Deprecated = true)]
[ApiVersion(2)]
[Route("api/polls/{pollId}/[controller]")]
[ApiController]
[HasPermission(Permissions.Results)]
public class ResultsController(IResultService resultService) : ControllerBase
{
    private readonly IResultService _resultService = resultService;

    [HttpGet("row-data")]
    public async Task<IActionResult> PollsVotes([FromRoute] int pollId, CancellationToken cancellation)
    {
        var result = await _resultService.GetPollVotesAsync(pollId, cancellation);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); 
    }

    [HttpGet("votes-per-day")]
    public async Task<IActionResult> VotesPerDay([FromRoute] int pollId, CancellationToken cancellation)
    {
        var result = await _resultService.GetVotesPerDayAsync(pollId, cancellation);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("votes-per-question")]
    public async Task<IActionResult> VotesPerQuestion([FromRoute] int pollId, CancellationToken cancellation)
    {
        var result = await _resultService.GetVotesPerQuestionAsync(pollId, cancellation);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}