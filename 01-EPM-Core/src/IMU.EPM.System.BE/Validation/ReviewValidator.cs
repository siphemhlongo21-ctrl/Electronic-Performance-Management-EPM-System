using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace IMU.EPM.System.BE
{
  public partial class Review
  {

    protected override IValidator GetValidator()
    {
      return new ReviewValidator();
    }

    class ReviewValidator: AbstractValidator<Review>
    {

      public ReviewValidator()
      {
        RuleFor(x => x.ServiceNumber).NotEmpty().WithMessage("Service number should not be empty.");
        RuleFor(x => x.ManagerServiceNumber).NotEmpty().WithMessage("Manager service number should not be empty.");
        RuleFor(x => x.ReviewStatusId).NotEqual(ReviewStatusEnum.None).WithMessage("Invalid review status.");
        RuleFor(x => x.AddedByServiceNumber).NotEmpty().WithMessage("Service number of person creating plan should not be empty.");
        RuleFor(x => x.DateCreated).NotEmpty().WithMessage("The date of this record entry should not be empty.");
      }

    }
  }
}
