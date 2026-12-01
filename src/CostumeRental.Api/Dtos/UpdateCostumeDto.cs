using CostumeRental.Api.Models;

namespace CostumeRental.Api.Dtos;

public class UpdateCostumeDto
{
    public string Name { get; set; } = string.Empty;

    public int HeightFrom { get; set; }

    public int HeightTo { get; set; }

    public decimal Price { get; set; }

    public decimal Deposit { get; set; }

    public ServiceStatus ServiceStatus { get; set; }

    public string? ServiceNote { get; set; }

    public string? PhotoUrl { get; set; }

    public byte[] RowVersion { get; set; } = [];
}