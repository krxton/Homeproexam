using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return Ok(new { message = "เพิ่มหนังสือสำเร็จแล้ว!", data = book });
    }

    // 2. API สำหรับดึงข้อมูลหนังสือทั้งหมดที่มี (GET: api/book)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var books = await _context.Books.ToListAsync();
        books = books.OrderBy(b => b.name).ToList();
        return Ok(books);
    }
}