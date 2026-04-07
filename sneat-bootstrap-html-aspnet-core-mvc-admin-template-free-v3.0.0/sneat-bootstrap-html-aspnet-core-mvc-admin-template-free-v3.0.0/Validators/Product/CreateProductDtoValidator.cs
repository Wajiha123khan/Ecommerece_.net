using AspnetCoreMvcFull.DTOs.Product;
using FluentValidation;

namespace AspnetCoreMvcFull.Validators.Product;

public class CreateProductDtoValidator : AbstractValidator<CreateProductDto> //ye validator CreateProductDto object ke rules define karega
{
    public CreateProductDtoValidator()
    {
        RuleFor(x => x.Name) //Name field ke liye rules:
                            // 1️⃣ empty nahi ho sakta
                            // 2️⃣ max length 200 characters
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description) //Description 2000 characters se zyada nahi ho sakta.
            .MaximumLength(2000); // Empty allowed hai.

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Stock) // Stock negative nahi ho sakta.
            .GreaterThanOrEqualTo(0);
    }
}
