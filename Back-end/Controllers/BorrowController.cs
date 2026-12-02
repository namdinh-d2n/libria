using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowController : ControllerBase
{
    private readonly IBorrowService _borrowService;

    public BorrowController(IBorrowService borrowService)
    {
        _borrowService = borrowService;
    }

    [HttpPost("validate")]
    public async Task<IActionResult> ValidateBorrowEligibility([FromBody] CreateBorrowSlipRequest request)
    {
        var result = await _borrowService.ValidateBorrowEligibilityAsync(request.CardNumber, request.Barcodes);
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateBorrowSlip([FromBody] CreateBorrowSlipRequest request)
    {
        try
        {
            var slip = await _borrowService.CreateBorrowSlipAsync(request, librarianId: 2);
            return Ok(slip);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("return")]
    public async Task<IActionResult> ReturnBook([FromBody] ReturnBookRequest request)
    {
        var response = await _borrowService.ReturnBookAsync(request);
        if (!response.Success)
        {
            return BadRequest(response);
        }
        return Ok(response);
    }

    [HttpGet("slips")]
    public async Task<IActionResult> GetBorrowSlips([FromQuery] string? status, [FromQuery] string? search)
    {
        var slips = await _borrowService.GetBorrowSlipsAsync(status, search);
        return Ok(slips);
    }

    [HttpGet("reader-history/{readerId}")]
    public async Task<IActionResult> GetReaderHistory(int readerId)
    {
        var history = await _borrowService.GetReaderHistoryAsync(readerId);
        return Ok(history);
    }
}
