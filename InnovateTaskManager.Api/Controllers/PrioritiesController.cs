using Api.Dtos.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/priorities")]
public sealed class PrioritiesController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<DictionaryItemDto>> GetAll()
    {
        var priorities = new List<DictionaryItemDto>
        {
            new(1, "Low"),
            new(2, "Medium"),
            new(3, "High")
        };

        return Ok(priorities);
    }
}