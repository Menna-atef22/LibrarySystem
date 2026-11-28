using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LibrarySystem.Dtos.AuthorDtos;
using LibrarySystem.Filters;
using LibrarySystem.Services;

namespace LibrarySystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ServiceFilter(typeof(ActionExecutionLoggingFilter))]
    [Authorize]
    public class AuthorsController(IAuthorService service) : ControllerBase
    {
        // GET: api/authors?pageNumber=1&pageSize=10&searchTerm=orwell
        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10, string? searchTerm = null)
        {
            var result = await service.GetAllAsync(pageNumber, pageSize, searchTerm);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetByIdAsync(id);

            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAuthorRequest request)
        {
            var result = await service.CreateAsync(request);

            return result.IsSuccess
                ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result)
                : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateAuthorRequest request)
        {
            var result = await service.UpdateAsync(request);

            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteAsync(id);

            return result.IsSuccess ? NoContent() : NotFound(result);
        }
    }
}
