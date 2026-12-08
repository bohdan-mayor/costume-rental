using System.ComponentModel.DataAnnotations;
using CostumeRental.Api.Dtos;

namespace CostumeRental.Api.Tests;

public class CreateCostumeDtoTests
{
    [Fact]
    public void Validate_HeightFrom_Bigger_Than_HeightTo_ReturnsOneError()
    {
        // Arrange
        var dto = new CreateCostumeDto
        {
            HeightFrom = 150,
            HeightTo = 100
        };

        // Act
        var errors = dto.Validate(new ValidationContext(dto)).ToList();

        // Assert
        Assert.Single(errors);
    }


    [Fact]
    public void Validate_HeightFrom_Less_Than_HeightTo_ReturnsNoErrors()
    {
        // Arrange
        var dto = new CreateCostumeDto
        {
            HeightFrom = 100,
            HeightTo = 150
        };

        // Act
        var errors = dto.Validate(new ValidationContext(dto)).ToList();

        // Assert
        Assert.Empty(errors);
    }


    [Fact]
    public void Validate_HeightFrom_Equals_HeightTo_ReturnsNoErrors()
    {
        // Arrange
        var dto = new CreateCostumeDto
        {
            HeightFrom = 100,
            HeightTo = 100
        };

        // Act
        var errors = dto.Validate(new ValidationContext(dto)).ToList();

        // Assert
        Assert.Empty(errors);
    }
}
