namespace Application.Validators;

using FluentValidation;
using Application.DTOs;


public class CreateHouseDtoValidator : AbstractValidator<CreateHouseDto>
{
    public CreateHouseDtoValidator()
    {
        RuleFor(x => x.HouseProjectId).GreaterThan(0);
        RuleFor(x => x.TotalArea).GreaterThanOrEqualTo(0);
        RuleFor(x => x.FloorCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.RoomCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.BathroomCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.RoofType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.FoundationType).NotEmpty().MaximumLength(100);
    }
}

public class UpdateHouseDtoValidator : AbstractValidator<UpdateHouseDto>
{
    public UpdateHouseDtoValidator()
    {
        Include(new CreateHouseDtoValidator());
    }
}

