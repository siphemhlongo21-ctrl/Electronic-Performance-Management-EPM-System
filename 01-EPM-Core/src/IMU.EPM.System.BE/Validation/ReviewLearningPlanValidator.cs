using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public partial class ReviewLearningPlan
  {

    protected override IValidator GetValidator()
    {
      return new ReviewLearningPlanValidator();
    }
    
    class ReviewLearningPlanValidator: AbstractValidator<ReviewLearningPlan>
    {
      public ReviewLearningPlanValidator()
      {
        RuleFor(x => x.ReviewId).GreaterThan(0).WithMessage("The review is not yet captured.");
        RuleFor(x => x.SkillsPerformanceGap).NotEmpty().WithMessage("Skills / Performance Gap should not be empty.");
        RuleFor(x => x.OutcomeExpected).NotEmpty().WithMessage("Outcome should not be empty.");        
        RuleFor(x => x.TrainingDevelopmentActivity).NotEmpty().WithMessage("Training / Development activity should not be empty.");
        RuleFor(x => x.ModeOfDelivery).NotEmpty().WithMessage("Mode of delivery should not be empty.");
        RuleFor(x => x.StartDate).NotEmpty().WithMessage("Start date should not be empty.");
        RuleFor(x => x.EndDate).NotEmpty().WithMessage("End date should not be empty.");
        RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate).WithMessage("The end date should be after the start date.");
        RuleFor(x => x.OpportunityCreated).NotEmpty().WithMessage("Opportunity created should not be empty.");
        RuleFor(x => x.SupportPerson).NotEmpty().WithMessage("Support person should not be empty.");
        RuleFor(x => x.AddedByServiceNumber).NotEmpty().WithMessage("Service number of person adding learning plan should not be empty.");
        RuleFor(x => x.DateAdded).NotEmpty().WithMessage("The date of this record entry should not be empty.");
      }
    }
  }
}
