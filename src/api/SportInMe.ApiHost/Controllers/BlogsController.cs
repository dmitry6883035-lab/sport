using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportInMe.ApiContracts.Blogs;
using SportInMe.Logic.Blogs;

namespace SportInMe.ApiHost.Controllers;

[ApiController]
[Route("api/blogs")]
[Authorize]
public sealed class BlogsController(BlogService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<BlogsListResponse>> List(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int? pageSize = null,
        CancellationToken ct = default) =>
        Ok(await service.GetListAsync(search, page, pageSize, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BlogPostDetailDto>> GetById(int id, CancellationToken ct)
    {
        var post = await service.GetByIdAsync(id, ct);
        if (post is null) return NotFound();
        return Ok(post);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BlogPostDetailDto>> Update(int id, [FromBody] UpdateBlogPostRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest("Title is required.");

        var post = await service.UpdateAsync(id, request, ct);
        if (post is null) return NotFound();
        return Ok(post);
    }
}
