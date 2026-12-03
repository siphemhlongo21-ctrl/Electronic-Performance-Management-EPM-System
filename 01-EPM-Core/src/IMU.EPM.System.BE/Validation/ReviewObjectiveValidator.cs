using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
namespace IMU.EPM.System.BE
{

  public partial class ReviewObjective
  {
    class ReviewObjectiveValidator : AbstractValidator<ReviewObjective>
    {
      public ReviewObjectiveValidator()
      {
        RuleFor(x => x.DepartmentObjective).NotEmpty().WithMessage("Department objective must be filled.");
        RuleFor(x => x.JobObjective).NotEmpty().WithMessage("Job objective must be filled.");
        RuleFor(x => x.ReviewId).GreaterThan(0).WithMessage("Invalid review identification.");
        RuleFor(x => x.AddedByServiceNumber).NotEmpty().WithMessage("Service number of person adding objectives should not be empty.");
        RuleFor(x => x.DateAdded).NotEmpty().WithMessage("The date of this record entry should not be empty.");

      }
    }

    protected override IValidator GetValidator()
    {
      return new ReviewObjectiveValidator();
    }
  }
}
