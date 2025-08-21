using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public UsersController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    //  GET all users (with Profile, Posts, and Tags)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
    {
        var users = await _context.Users
            .Include(u => u.Profile)
            .Include(u => u.Posts).ThenInclude(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .ProjectTo<UserDto>(_mapper.ConfigurationProvider) // AutoMapper projection
            .ToListAsync();

        return Ok(users);
    }

    //  POST create a new user
    [HttpPost]
    public async Task<ActionResult<UserDto>> Create(CreateUserDto dto)
    {
        var user = _mapper.Map<User>(dto);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var result = _mapper.Map<UserDto>(user);
        return CreatedAtAction(nameof(GetAll), new { id = user.Id }, result);
    }
}
