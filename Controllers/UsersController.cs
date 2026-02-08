using Error_Handling.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Error_Handling.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // POST: api/users
        [HttpPost]
        public IActionResult CreateUser([FromBody] UserRequest request)
        {
            // 1. VALIDATION ERROR
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiError
                {
                    Code = "VALIDATION_ERROR",
                    Message = "Input validation failed",
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            // 2. BUSINESS RULE EXAMPLE: Duplicate email
            if (request.Email == "test@example.com")
            {
                return Conflict(new ApiError
                {
                    Code = "EMAIL_ALREADY_EXISTS",
                    Message = "A user with this email already exists.",
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            // 3. SUCCESS CASE
            return Ok(new
            {
                Message = "User created successfully",
                Email = request.Email
            });
        }


        // GET: api/users/{id}
        [HttpGet("{id:int}")]
        public IActionResult GetUser(int id)
        {
            // Simulate not found
            if (id <= 0)
            {
                return NotFound(new ApiError
                {
                    Code = "USER_NOT_FOUND",
                    Message = "User not found with the given ID.",
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            // Example success response
            return Ok(new
            {
                Id = id,
                Email = "user@example.com"
            });
        }


        // GET: api/users/error
        // This intentionally throws an exception to test global error middleware.
        [HttpGet("error")]
        public IActionResult ForceError()
        {
            throw new Exception("Simulated unexpected exception!");
        }

        [HttpGet("external-test")]
        public async Task<IActionResult> TestExternalCall([FromServices] IHttpClientFactory httpClientFactory)
        {
            var client = httpClientFactory.CreateClient("external");

            // hit an invalid URL to force retries
            var response = await client.GetAsync("https://localhost:9999/does-not-exist");

            var content = await response.Content.ReadAsStringAsync();
            return Ok(new { status = response.StatusCode, content });
        }
    }

}
