using Api.Dtos.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/statuses")]
public sealed class StatusesController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<DictionaryItemDto>> GetAll()
    {
        var statuses = new List<DictionaryItemDto>
        {
            new(1, "Pending"),
            new(2, "InProgress"),
            new(3, "Completed")
        };

        return Ok(statuses);
    }
}