using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _context;
    public UserController(AppDbContext context)
    {
        _context = context;
    }
    [HttpPost("register")]
    public async Task<IActionResult> Post(User user)
    {
        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return Ok(new { message = "Insertสำเร็จแล้ว!", data = user });

    }

    [HttpPost("login")]
    public async Task<IActionResult> Post(Login ln)
    {
        var user = await _context.Users.FirstOrDefaultAsync<User>(u => u.username == ln.username && u.password == ln.password);
        if (user == null)
        {
            return NotFound(new { message = "ไม่พบผู้ใช้นี้ในระบบ!" });
        }
        return Ok(new { message = "Loginสำเร็จแล้ว!", data = user });

    }
}
