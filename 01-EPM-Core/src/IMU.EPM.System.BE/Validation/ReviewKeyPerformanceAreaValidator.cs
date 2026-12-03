using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public partial class ReviewKeyPerformanceArea
  {

    protected override IValidator GetValidator()
    {
      return new ReviewKeyPerformanceAreaValidator();
    }
    class ReviewKeyPerformanceAreaValidator : AbstractValidator<ReviewKeyPerformanceArea>
    {
      public ReviewKeyPerformanceAreaValidator()
      {
        RuleFor(x => x.KeyPerformanceArea).NotEmpty().WithMessage("Performance area should not be empty.");
        RuleFor(x => x.Weighting).Must(x => WeightingBetween(x)).WithMessage("Weighting should be between 1 and 90");
        RuleFor(x => x.AddedByServiceNumber).NotEmpty().WithMessage("Service number of person adding KPA record should not be empty.");
        RuleFor(x => x.DateAdded).NotEmpty().WithMessage("The date of this record entry should not be empty.");
      }
      bool WeightingBetween(int? weighting)
      {
        if (!weighting.HasValue) return true;
        return weighting.Value >= 1 && weighting.Value <= 90;
      }
    }
  }
}
