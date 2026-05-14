using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendingAPI.Data;
using VendingAPI.Models;

namespace VendingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MaintenanceController : ControllerBase
{
    private readonly AppDbContext _context;
    public MaintenanceController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Maintenance>>> GetMaintenances()
    {
        return await _context.Maintenances
            .Include(m => m.Machine)
            .Include(m => m.DoneByUser)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Maintenance>> GetMaintenance(int id)
    {
        var m = await _context.Maintenances
            .Include(x => x.Machine)
            .Include(x => x.DoneByUser)
            .FirstOrDefaultAsync(x => x.NoteID == id);
        if (m == null) return NotFound();
        return m;
    }

    [HttpPost]
    public async Task<ActionResult<Maintenance>> PostMaintenance(Maintenance maintenance)
    {
        _context.Maintenances.Add(maintenance);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetMaintenance), new { id = maintenance.NoteID }, maintenance);
    }
}