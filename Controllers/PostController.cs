using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public PostsController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PostDto>>> GetAll()
    {
        var posts = await _context.Posts
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .ProjectTo<PostDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return Ok(posts);
    }

    [HttpPost("{userId:int}")]
    public async Task<ActionResult<PostDto>> Create(int userId, CreatePostDto dto)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user is null) return NotFound("User not found");

        var post = _mapper.Map<Post>(dto);
        post.UserId = userId;

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = post.Id }, _mapper.Map<PostDto>(post));
    }

    [HttpPost("{postId:int}/tags/{tagId:int}")]
    public async Task<IActionResult> AddTag(int postId, int tagId)
    {
        var exists = await _context.Posts.AnyAsync(p => p.Id == postId)
                     && await _context.Tags.AnyAsync(t => t.Id == tagId);

        if (!exists) return NotFound();

        var already = await _context.PostTags.FindAsync(postId, tagId);
        if (already is not null) return NoContent();

        _context.PostTags.Add(new PostTag { PostId = postId, TagId = tagId });
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

