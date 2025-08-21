using Microsoft.AspNetCore.Mvc;
using SafeVault.Services;

namespace SafeVault.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubmissionController : ControllerBase
{
    [HttpPost]
    [Route("submit")] // POST api/submission/submit
    public IActionResult Submit([FromForm] SubmissionRequest request)
    {
        try
        {
            var username = InputSanitizer.ValidateUsername(request.Username);
            var email = InputSanitizer.ValidateEmail(request.Email);
            // Example of sanitized free text if expanded later
            // Save using parameterized queries / EF (to be added in Step 3)
            return Ok(new { username, email, status = "accepted" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

public class SubmissionRequest
{
    public string? Username { get; set; }
    public string? Email { get; set; }
}
