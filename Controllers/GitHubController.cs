using CvSite.Service;
using Microsoft.AspNetCore.Mvc;

namespace CvSite.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

    public GitHubController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    [HttpGet("portfolio")]
    public async Task<IActionResult> GetPortfolio()
    {
        var portfolio = await _gitHubService.GetPortfolioAsync();
        return Ok(portfolio);
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchRepositories(
        [FromQuery] string? repoName,
        [FromQuery] string? language,
        [FromQuery] string? userName)
    {
        if (string.IsNullOrWhiteSpace(repoName) &&
            string.IsNullOrWhiteSpace(language) &&
            string.IsNullOrWhiteSpace(userName))
        {
            return BadRequest("יש להזין לפחות קריטריון חיפוש אחד");
        }

        var result = await _gitHubService.SearchRepositoriesAsync(repoName, language, userName);
        return Ok(result);
    }
}
