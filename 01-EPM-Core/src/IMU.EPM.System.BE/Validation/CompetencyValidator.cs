using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public partial class Competency
  {

    protected override IValidator GetValidator()
    {
      return new CompetencyValidator();
    }

    class CompetencyValidator : AbstractValidator<Competency>
    {
      public CompetencyValidator()
      {
        RuleFor(x => x.ReviewId).GreaterThan(0).WithMessage("The review is not yet captured.");
        RuleFor(x => x.ReviewCompetency).NotEmpty().WithMessage("Competency should not be empty.");
        RuleFor(x => x.Remark).NotEmpty().WithMessage("Remark should not be empty.");
        RuleFor(x => x.PerformanceStandard).NotEmpty().WithMessage("Performance standard should not be empty.");
        RuleFor(x => x.AddedByServiceNumber).NotEmpty().WithMessage("Service number of person adding competency record should not be empty.");
        RuleFor(x => x.DateAdded).NotEmpty().WithMessage("The date of this record entry should not be empty.");
      }
    }
  }
}
