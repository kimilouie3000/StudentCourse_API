using Microsoft.AspNetCore.Mvc;

namespace StudentCourseApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsCourseApiController : ControllerBase
{
    [HttpGet]
    public IActionResult GetStudents()
    {
        return Ok(new[] { new { Id = 1, FullName = "John Doe" } });
    }
}
