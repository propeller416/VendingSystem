using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendingAPI.Data;
using VendingAPI.Models;

namespace VendingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VendingMachinesController : ControllerBase
{
    private readonly AppDbContext _context;
    public VendingMachinesController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VendingMachine>>> GetMachines()
    {
        return await _context.VendingMachines
            .Include(v => v.PaymentType)
            .Include(v => v.Status)
            .Include(v => v.Country)
            .Include(v => v.LastCheckedByUser)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VendingMachine>> GetMachine(int id)
    {
        var v = await _context.VendingMachines
            .Include(m => m.PaymentType)
            .Include(m => m.Status)
            .Include(m => m.Country)
            .Include(m => m.LastCheckedByUser)
            .FirstOrDefaultAsync(m => m.MachineID == id);
        if (v == null) return NotFound();
        return v;
    }

    [HttpPost]
    public async Task<ActionResult<VendingMachine>> PostMachine(VendingMachine machine)
    {
        // Проверка уникальности (дублирование SQL-ограничений для понятных сообщений)
        if (await _context.VendingMachines.AnyAsync(v => v.SerialNumber == machine.SerialNumber))
            return BadRequest(new { message = "ТА с таким серийным номером уже существует" });

        if (await _context.VendingMachines.AnyAsync(v => v.InventoryNumber == machine.InventoryNumber))
            return BadRequest(new { message = "ТА с таким инвентарным номером уже существует" });

        // Проверка дат
        if (machine.DateOfCommissioning < machine.ManufactureDate || 
            machine.DateOfCommissioning > machine.InventoryDate)
            return BadRequest(new { message = "Дата ввода в эксплуатацию должна быть между датой изготовления и датой инвентаризации" });

        if (machine.LastVerificationDate.HasValue && 
            (machine.LastVerificationDate.Value < machine.ManufactureDate || 
             machine.LastVerificationDate.Value > DateTime.Now))
            return BadRequest(new { message = "Дата поверки не может быть раньше изготовления или позже текущей даты" });

        if (machine.InventoryDate < machine.ManufactureDate || machine.InventoryDate > DateTime.Now)
            return BadRequest(new { message = "Дата инвентаризации вне допустимого диапазона" });

        if (machine.DateOfNextFixing <= machine.InventoryDate)
            return BadRequest(new { message = "Дата следующего ремонта должна быть позже даты инвентаризации" });

        if (machine.ResourceHours <= 0)
            return BadRequest(new { message = "Ресурс должен быть положительным числом" });

        if (machine.MaintenanceTimeHours < 1 || machine.MaintenanceTimeHours > 20)
            return BadRequest(new { message = "Время обслуживания должно быть от 1 до 20 часов" });

        _context.VendingMachines.Add(machine);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetMachine), new { id = machine.MachineID }, machine);
    }
}