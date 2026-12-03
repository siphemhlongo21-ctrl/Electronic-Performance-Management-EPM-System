using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public partial class ReviewException
  {
    class ReviewExceptionValidator : AbstractValidator<ReviewException>
    {
      public ReviewExceptionValidator()
      {
        RuleFor(x => x.ExceptionServiceNumber).NotEmpty().WithMessage("The service number of the person being added as an exception is required.");
        RuleFor(x => x.AddedByServiceNumber).NotEmpty().WithMessage("The service number of the person adding exception is required.");
        RuleFor(x => x.ExceptionStartDate).GreaterThanOrEqualTo(DateTime.Today).WithMessage("The exception start date should not be before today.");
        RuleFor(x => x.ExceptionEndDate).GreaterThan(e => e.ExceptionStartDate).WithMessage("The exception end date should not be before start date of the exception.");
        RuleFor(x => x.ReviewPeriodId).GreaterThan(0).WithMessage("Invalid review financial year.");
        RuleFor(x => x.ReviewExceptionTypeId).NotEqual(ReviewExceptionTypeEnum.None).WithMessage("Invalid review exception type.");
      }
    }
  }
  
}
