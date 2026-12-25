using Cars.Data.DTOs;
using Cars.Validators;
using FluentValidation;

namespace CarsUnitTests;

public class CarDtoValidatorTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData(0, true)]
    [InlineData(1, false)]
    [InlineData(-1, false)]
    public void ValidatesDeletedFlag(int? deleted, bool expectedValid)
    {
        var car = new CarDto
        {
            Name = "Roadster",
            Mpg = "30",
            Cylinders = "4",
            Displacement = "2",
            Horsepower = "150",
            Weight = "2500",
            Acceleration = "8",
            ModelYear = "2024",
            Origin = "USA",
            Is_Deleted = deleted
        };

        var result = new CarDtoValidator().Validate(car);

        Assert.Equal(expectedValid, result.IsValid);
        if (!expectedValid)
        {
            var error = Assert.Single(result.Errors);
            Assert.Equal(nameof(CarDto.Is_Deleted), error.PropertyName);
#if OPTIONS
            Assert.Equal(Severity.Warning, error.Severity);
#else
            Assert.Equal(Severity.Error, error.Severity);
#endif
        }
    }
}
