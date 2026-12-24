using Cars.Data.DTOs;
using FluentValidation;

namespace Cars.Validators
{
    public class CarDtoValidator : AbstractValidator<CarDto>
    {
        public CarDtoValidator()
        {
            RuleFor(car => car.Is_Deleted)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .Equal(0)
                .WithMessage("Car must have value zero");
        }
    }
}
