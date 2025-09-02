using MediaJobs.Common.Contracts;
using MediaJobs.Common.Contracts.Jobs.Response;
using MediaJobs.Domain.IRepositories;
using Microsoft.AspNetCore.Mvc;

namespace MediaJobs.Api.Controllers;

[Route(ApiRoutes.BaseRoute)]
[Produces("application/json")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
[ApiController]
public class JobController(IJobRepository jobRepository) : BaseController
{
    private readonly IJobRepository _jobRepository = jobRepository;

    [HttpGet("{id:Guid}")]
    [ProducesResponseType(typeof(JobDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetJobById(Guid id, CancellationToken token)
    {
        var result = await _jobRepository.GetByIdAsync(id, token);
        return result!.IsError
            ? HandleErrorResponse(result.Errors)
            : Ok(result);
    }
}
