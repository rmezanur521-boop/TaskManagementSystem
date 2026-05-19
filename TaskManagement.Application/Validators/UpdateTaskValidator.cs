using FluentValidation;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Validators
{
    public class UpdateTaskValidator : AbstractValidator<UpdateTaskDto>
    {
        public UpdateTaskValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid task ID.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

            RuleFor(x => x.Status)
                .InclusiveBetween(1, 4).WithMessage("Invalid status.");

            RuleFor(x => x.Priority)
                .InclusiveBetween(1, 4).WithMessage("Invalid priority.");
        }
    }
}