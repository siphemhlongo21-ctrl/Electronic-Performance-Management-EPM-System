using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public partial class PlanApprovalFile
  {
    protected override IValidator GetValidator()
    {
      return new PlanApprovalFileValidator();
    }
    class PlanApprovalFileValidator: AbstractValidator<PlanApprovalFile>
    {
      public PlanApprovalFileValidator()
      {
        RuleFor(x => x.FileName).NotEmpty().WithMessage("File name is required.");       
        RuleFor(x => x.AddedBy).NotEmpty().WithMessage("Service number of the person uploading file is required.");
        RuleFor(x => x.PlanApprovalStageId).NotEqual(PlanApprovalStageEnum.None).WithMessage("Invalid plan stage.");
      }
    }
  }
}
