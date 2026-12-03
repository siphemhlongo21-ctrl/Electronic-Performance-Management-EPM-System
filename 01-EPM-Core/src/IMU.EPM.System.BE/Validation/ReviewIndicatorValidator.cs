using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace IMU.EPM.System.BE
{
  public partial class ReviewIndicator
  {

    protected override IValidator GetValidator()
    {
      return new ReviewIndicatorValidator();
    }
    class ReviewIndicatorValidator: AbstractValidator<ReviewIndicator>
    {
      public ReviewIndicatorValidator()
      {
        RuleFor(x => x.ReviewKeyPerformanceAreaId).GreaterThan(0).WithMessage("The indicator does not belong to any kpa.");
        RuleFor(x => x.Indicator).NotEmpty().WithMessage("The indicator should not be empty.");
        RuleFor(x => x.Weighting).Must(x => WeightingBetween(x)).WithMessage("Weighting should be between 1 and 90");
        RuleFor(x => x.MidTermScore).Must(x => ScoreBetween(x)).WithMessage("Midterm score should be between 1 and 5");
        RuleFor(x => x.FinalScore).Must(x => ScoreBetween(x)).WithMessage("Final score should be between 1 and 5");
        RuleFor(x => x.AddedByServiceNumber).NotEmpty().WithMessage("Service number of person adding KPI record should not be empty.");
        RuleFor(x => x.DateAdded).NotEmpty().WithMessage("The date of this record entry should not be empty.");
      }

      bool ScoreBetween(Nullable<int> score)
      {
        if (score.HasValue)
        {
          return (score.Value >= 1 && score.Value <= 5);
        }
        return true;
      }
      bool WeightingBetween(int weighting)
      {
        return (weighting >= 1 && weighting <= 90);
      }

    }
  }
}
