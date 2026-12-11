using Microsoft.AspNetCore.Mvc;

namespace CRUD.Api.Controllers.Security;

[ApiController]
[Route("User")]
public class UserController : ControllerBase
{
    private readonly ILogger<UserController> _logger;
}