using FluentValidation;
using MintaZh2.Data;
using MintaZh2.DTOs;

namespace MintaZh2.Contracts
{
    public class CreateEquipmentRequestValidator : AbstractValidator<CreateEquipmentRequest>
    {
        public CreateEquipmentRequestValidator(LabDbContext _context)
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);
            RuleFor(x => x.Room)
                .MaximumLength(20)
                .NotEmpty();
        }
    }
}
