using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public partial class ReviewPeriod
  {
    protected override IValidator GetValidator()
    {
      return new ReviewPeriodValidator();
    }

    class ReviewPeriodValidator : AbstractValidator<ReviewPeriod>
    {
      public ReviewPeriodValidator()
      {
        RuleFor(x => x.Period).NotEmpty().WithMessage("Financial year is required.");
        RuleFor(x => x.PlanCreationStartDate).NotEmpty().WithMessage("Plan creation start date is required.");
        RuleFor(x => x.PlanCreationEndDate).NotEmpty().WithMessage("Plan creation  end date is required.");
        RuleFor(x => x.PlanCreationEndDate).GreaterThan(x => x.PlanCreationStartDate).WithMessage("Plan creation end date should be after the plan creation start date.");
        RuleFor(x => x.MidTermReviewStartDate).NotEmpty().WithMessage("Midterm review start date is required.");
        RuleFor(x => x.MidTermReviewEndDate).NotEmpty().WithMessage("Midterm review end date is required.");
        RuleFor(x => x.MidTermReviewEndDate).GreaterThan(x => x.MidTermReviewStartDate).WithMessage("Midterm review end date should be after the midterm review start date.");
        RuleFor(x => x.FinalReviewStartDate).NotEmpty().WithMessage("Final review start date is required.");
        RuleFor(x => x.FinalReviewEndDate).NotEmpty().WithMessage("Final review end date is required.");
        RuleFor(x => x.FinalReviewEndDate).GreaterThan(x => x.FinalReviewStartDate).WithMessage("Final review end date should not be before the final review start date.");
        RuleFor(x => x.AddedByServiceNumber).NotEmpty().WithMessage("The service number of person making this entry is required.");
        RuleFor(x => x.DateAdded).NotEmpty().WithMessage("The date this entry is made is required.");
      }
    }
  }  
}
