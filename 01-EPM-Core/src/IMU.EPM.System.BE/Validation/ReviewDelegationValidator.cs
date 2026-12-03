using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public partial class ReviewDelegation
  {

    protected override IValidator GetValidator()
    {
      return new ReviewDelegationValidator();
    }

    class ReviewDelegationValidator : AbstractValidator<ReviewDelegation>
    {

      public ReviewDelegationValidator()
      {        
        RuleFor(d => d.ManagerServiceNumber).NotEmpty().WithMessage("Manager service number should not be empty.");
        RuleFor(d => d.DelegateeServiceNumber).NotEmpty().WithMessage("Delegatee service number should not be empty.");
        RuleFor(d => d.AddedByServiceNumber).NotEmpty().WithMessage("Service number of the person adding delegatee is required");        
        RuleFor(d => d.ManagerServiceNumber).NotEmpty().WithMessage("Manager service number should not be empty.");
        RuleFor(x => x.ReviewDelegationTypeId).NotEqual(ReviewDelegationTypeEnum.None).WithMessage("Invalid delegation type.");
        RuleFor(x => x.StartDate).NotEmpty().WithMessage("Start date is required");
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate).WithMessage("End date should not be before end date.");
        RuleFor(x => x.LastUpdated).NotEmpty().WithMessage("Last updated dated is required.");

      }      
    }
  }
}
