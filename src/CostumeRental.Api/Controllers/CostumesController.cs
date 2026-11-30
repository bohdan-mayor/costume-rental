using CostumeRental.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CostumeRental.Api.Dtos;

namespace CostumeRental.Api.Controllers;

[ApiController]
[Route("[controller]")]

public class CostumesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CostumesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet(Name = "GetCostumes")]
    public async Task<List<CostumeDto>> GetCostumes()
    {
        return await _context.Costumes.Select(c => new CostumeDto
        {
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            HeightFrom = c.HeightFrom,
            HeightTo = c.HeightTo,
            Price = c.Price,
            Deposit = c.Deposit,
            ServiceStatus = c.ServiceStatus,
            ServiceNote = c.ServiceNote,
            PhotoUrl = c.PhotoUrl,
            LastReservedAt = c.LastReservedAt,
            RowVersion = c.RowVersion
        }).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CostumeDto>> GetCostume(int id)
    {
        var costume = await _context.Costumes.Where(c => c.Id == id)
            .Select(c => new CostumeDto { 
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            HeightFrom = c.HeightFrom,
            HeightTo = c.HeightTo,
            Price = c.Price,
            Deposit = c.Deposit,
            ServiceStatus = c.ServiceStatus,
            ServiceNote = c.ServiceNote,
            PhotoUrl = c.PhotoUrl,
            LastReservedAt = c.LastReservedAt,
            RowVersion = c.RowVersion})
            .FirstOrDefaultAsync();

        if (costume == null)
        {
            return NotFound();
        }

        return costume;
    }

}