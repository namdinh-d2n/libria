using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReadersController : ControllerBase
{
    private readonly IReaderService _readerService;

    public ReadersController(IReaderService readerService)
    {
        _readerService = readerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetReaders([FromQuery] string? search, [FromQuery] string? type, [FromQuery] string? status)
    {
        var readers = await _readerService.GetReadersAsync(search, type, status);
        return Ok(readers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetReaderById(int id)
    {
        var reader = await _readerService.GetReaderByIdAsync(id);
        if (reader == null) return NotFound(new { message = "Không tìm thấy độc giả." });
        return Ok(reader);
    }

    [HttpGet("card/{cardNumber}")]
    public async Task<IActionResult> GetReaderByCardNumber(string cardNumber)
    {
        var reader = await _readerService.GetReaderByCardNumberAsync(cardNumber);
        if (reader == null) return NotFound(new { message = "Không tìm thấy thẻ độc giả." });
        return Ok(reader);
    }

    [HttpPost]
    public async Task<IActionResult> CreateReader([FromBody] ReaderCreateUpdateDto dto)
    {
        try
        {
            var reader = await _readerService.CreateReaderAsync(dto);
            return CreatedAtAction(nameof(GetReaderById), new { id = reader.ReaderId }, reader);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateReader(int id, [FromBody] ReaderCreateUpdateDto dto)
    {
        try
        {
            var reader = await _readerService.UpdateReaderAsync(id, dto);
            if (reader == null) return NotFound(new { message = "Không tìm thấy độc giả để cập nhật." });
            return Ok(reader);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/toggle-status")]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var success = await _readerService.ToggleCardStatusAsync(id);
        if (!success) return NotFound(new { message = "Không tìm thấy độc giả." });
        return Ok(new { message = "Cập nhật trạng thái thẻ thành công." });
    }

    [HttpPost("{id}/pay-debt")]
    public async Task<IActionResult> PayDebt(int id, [FromBody] PayDebtRequest req)
    {
        var success = await _readerService.PayDebtAsync(id, req.Amount);
        if (!success) return NotFound(new { message = "Không tìm thấy độc giả." });
        return Ok(new { message = "Thanh toán nợ phạt thành công." });
    }

    [HttpPost("{id}/extend")]
    public async Task<IActionResult> ExtendCard(int id, [FromBody] ExtendCardRequest req)
    {
        var success = await _readerService.ExtendCardAsync(id, req.Months);
        if (!success) return NotFound(new { message = "Không tìm thấy độc giả." });
        return Ok(new { message = "Gia hạn thẻ thành công." });
    }
}

public class PayDebtRequest
{
    public decimal Amount { get; set; }
}

public class ExtendCardRequest
{
    public int Months { get; set; } = 12;
}
