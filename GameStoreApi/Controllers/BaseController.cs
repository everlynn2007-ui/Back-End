using Microsoft.AspNetCore.Mvc;

namespace GameStoreApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BaseController : ControllerBase
{
    protected BadRequestObjectResult Error(string message) => BadRequest(new { message });
    protected NotFoundObjectResult NotFoundMessage(string message) => NotFound(new { message });
    protected ObjectResult ConflictMessage(string message) => StatusCode(409, new { message });
}
