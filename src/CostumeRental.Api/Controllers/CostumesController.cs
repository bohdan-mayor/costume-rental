using CostumeRental.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CostumeRental.Api.Dtos;
using CostumeRental.Api.Models;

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
    [ProducesResponseType<List<CostumeDto>>(StatusCodes.Status200OK)]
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
    [ProducesResponseType<CostumeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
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


    [HttpPost]
    [ProducesResponseType<CostumeDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CostumeDto>> CreateCostume(CreateCostumeDto dto)
    {
        var costume = new Costume
        {
            Name = dto.Name,
            HeightFrom = dto.HeightFrom,
            HeightTo = dto.HeightTo,
            Price = dto.Price,
            Deposit = dto.Deposit,
            ServiceStatus = dto.ServiceStatus,
            ServiceNote = dto.ServiceNote,
            PhotoUrl = dto.PhotoUrl
        };

        _context.Costumes.Add(costume);

        await _context.SaveChangesAsync();

        var createdCostume = new CostumeDto
        {
            Id = costume.Id,
            Code = costume.Code,
            Name = costume.Name,
            HeightFrom = costume.HeightFrom,
            HeightTo = costume.HeightTo,
            Price = costume.Price,
            Deposit = costume.Deposit,
            ServiceStatus = costume.ServiceStatus,
            ServiceNote = costume.ServiceNote,
            PhotoUrl = costume.PhotoUrl,
            LastReservedAt = costume.LastReservedAt,
            RowVersion = costume.RowVersion
        };

         return CreatedAtAction(nameof(GetCostume), new { id = costume.Id }, createdCostume);
    }


    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateCostume(int id, UpdateCostumeDto dto)
    {
        var costume = await _context.Costumes.FindAsync(id);

        if (costume == null)
        {
            return NotFound();
        }

        costume.Name = dto.Name;
        costume.HeightFrom = dto.HeightFrom;
        costume.HeightTo = dto.HeightTo;
        costume.Price = dto.Price;
        costume.Deposit = dto.Deposit;
        costume.ServiceStatus = dto.ServiceStatus;
        costume.ServiceNote = dto.ServiceNote;
        costume.PhotoUrl = dto.PhotoUrl;

        _context.Entry(costume).Property(p => p.RowVersion).OriginalValue = dto.RowVersion;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict();
        }

        return NoContent();
    }


    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCostume(int id)
    {
        var costume = await _context.Costumes.FindAsync(id);

        if (costume == null)
        {
            return NotFound();
        }

        costume.IsDeleted = true;

        await _context.SaveChangesAsync();

        return NoContent();
    }

}