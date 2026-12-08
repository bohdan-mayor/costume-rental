using CostumeRental.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace CostumeRental.Api.Dtos;

public class UpdateCostumeDto : IValidatableObject
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;


    [Range(30, 220)]
    public int HeightFrom { get; set; }


    [Range(30, 220)]
    public int HeightTo { get; set; }


    [Range(0.01, 99999999.99)]
    public decimal Price { get; set; }


    [Range(0, 99999999.99)]
    public decimal Deposit { get; set; }


    [EnumDataType(typeof(ServiceStatus))]
    public ServiceStatus ServiceStatus { get; set; }


    [MaxLength(500)]
    public string? ServiceNote { get; set; }


    [MaxLength(500)]
    public string? PhotoUrl { get; set; }


    [MinLength(1)]
    public byte[] RowVersion { get; set; } = [];


    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var errors = new List<ValidationResult>();

        if (HeightFrom > HeightTo)
        {
            errors.Add(new ValidationResult(
                "HeightTo must not be smaller than HeightFrom.",
                [nameof(HeightFrom)]));
        }

        return errors;
    }
}