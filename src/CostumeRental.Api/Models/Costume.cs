namespace CostumeRental.Api.Models;

public class Costume
{
    public int Id { get; set; }

    public int Code { get; set; }

    public string Name { get; set; } = string.Empty;

    public int HeightFrom { get; set; }

    public int HeightTo { get; set; }

    public decimal Price { get; set; }
    
    public decimal Deposit { get; set; }

    public ServiceStatus ServiceStatus { get; set; }

    public string? ServiceNote { get; set; }

    public bool IsDeleted { get; set; }

    public string? PhotoUrl { get; set; }

    public DateTime? LastReservedAt { get; set; }

    public byte[] RowVersion { get; set; } = [];
}