using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendingAPI.Data;
using VendingAPI.Models;

namespace VendingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly AppDbContext _context;
    public SalesController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Sale>>> GetSales()
    {
        return await _context.Sales
            .Include(s => s.Machine)
            .Include(s => s.Product)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Sale>> GetSale(int id)
    {
        var s = await _context.Sales
            .Include(x => x.Machine)
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x => x.SaleID == id);
        if (s == null) return NotFound();
        return s;
    }

    [HttpPost]
    public async Task<ActionResult<Sale>> PostSale(Sale sale)
    {
        if (sale.Quantity <= 0) return BadRequest("Количество должно быть больше 0");
        if (sale.SaleSum < 0) return BadRequest("Сумма не может быть отрицательной");

        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetSale), new { id = sale.SaleID }, sale);
    }
}