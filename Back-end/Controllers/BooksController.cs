using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<IActionResult> GetBooks(
        [FromQuery] string? search,
        [FromQuery] int? categoryId,
        [FromQuery] int? authorId,
        [FromQuery] bool? onlyAvailable)
    {
        var books = await _bookService.GetBooksAsync(search, categoryId, authorId, onlyAvailable);
        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookById(int id)
    {
        var book = await _bookService.GetBookByIdAsync(id);
        if (book == null) return NotFound(new { message = "Không tìm thấy sách." });
        return Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> CreateBook([FromBody] BookCreateUpdateDto dto)
    {
        try
        {
            var book = await _bookService.CreateBookAsync(dto);
            return CreatedAtAction(nameof(GetBookById), new { id = book.BookId }, book);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(int id, [FromBody] BookCreateUpdateDto dto)
    {
        try
        {
            var book = await _bookService.UpdateBookAsync(id, dto);
            if (book == null) return NotFound(new { message = "Không tìm thấy sách để cập nhật." });
            return Ok(book);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        try
        {
            var success = await _bookService.DeleteBookAsync(id);
            if (!success) return NotFound(new { message = "Không tìm thấy sách để xóa." });
            return Ok(new { message = "Xóa sách thành công." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/copies")]
    public async Task<IActionResult> AddCopy(int id, [FromBody] AddCopyRequest req)
    {
        try
        {
            var copy = await _bookService.AddCopyAsync(id, req.Barcode, req.Location);
            return Ok(copy);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("copies/{copyId}")]
    public async Task<IActionResult> UpdateCopy(int copyId, [FromBody] UpdateCopyRequest req)
    {
        var ok = await _bookService.UpdateCopyStatusAsync(copyId, req.Status, req.Location);
        if (!ok) return NotFound(new { message = "Không tìm thấy bản sao sách." });
        return Ok(new { message = "Cập nhật bản sao thành công." });
    }

    [HttpDelete("copies/{copyId}")]
    public async Task<IActionResult> DeleteCopy(int copyId)
    {
        try
        {
            var ok = await _bookService.DeleteCopyAsync(copyId);
            if (!ok) return NotFound(new { message = "Không tìm thấy bản sao sách." });
            return Ok(new { message = "Xóa bản sao thành công." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories() => Ok(await _bookService.GetCategoriesAsync());

    [HttpGet("publishers")]
    public async Task<IActionResult> GetPublishers() => Ok(await _bookService.GetPublishersAsync());

    [HttpGet("authors")]
    public async Task<IActionResult> GetAuthors() => Ok(await _bookService.GetAuthorsAsync());
}

public class AddCopyRequest
{
    public string Barcode { get; set; } = string.Empty;
    public string? Location { get; set; }
}

public class UpdateCopyRequest
{
    public string Status { get; set; } = "Sẵn sàng";
    public string? Location { get; set; }
}
