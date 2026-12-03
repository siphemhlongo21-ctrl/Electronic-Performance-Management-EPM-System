using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace IMU.EPM.System.BE
{
  public partial class ReviewApproval
  {

    protected override IValidator GetValidator()
    {
      return new ReviewApprovalValidator();
    }
    class ReviewApprovalValidator: AbstractValidator<ReviewApproval>
    {

      public ReviewApprovalValidator()
      {
        RuleFor(x => x.ReviewId).GreaterThan(0).WithMessage("Invalid review identification.");
        RuleFor(x => x.ReviewStatusId).NotEqual(ReviewStatusEnum.None).WithMessage("Invalid review status.");
        RuleFor(x => x.ApproverServiceNumber).NotEmpty().WithMessage("Approver service number should not be empty.");
        RuleFor(x => x.DateOfApproval).NotEmpty().WithMessage("Date of approval is required.");
      }
    }
  }
}
