using AspnetCoreMvcFull.DTOs.Customer;
using FluentValidation;

namespace AspnetCoreMvcFull.Validators.Customer;
 

 // ---- Create Validator ----
// Ye validator POST /api/customers pe chalega
public class CreateCustomerDtoValidator : AbstractValidator<Createcustomerdto>
{
    public CreateCustomerDtoValidator()
    {
        // FirstName: required, max 50 chars
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");
 
        // LastName: required, max 50 chars
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");
 
        // Email: required and valid format
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Please provide a valid email address.");
 
        // Password: required on create, minimum 6 characters
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters.");
 
        // Phone: required
        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone number is required.");
    }
}


// ---- Update Validator ----
// Ye validator PUT /api/customers/{id} pe chalega
// Password update yahan nahi hota (alag endpoint se handle karo)
public class UpdateCustomerDtoValidator : AbstractValidator<UpdateCustomerDto>
{
    public UpdateCustomerDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");
 
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");
 
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Please provide a valid email address.");
 
        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone number is required.");
    }
}