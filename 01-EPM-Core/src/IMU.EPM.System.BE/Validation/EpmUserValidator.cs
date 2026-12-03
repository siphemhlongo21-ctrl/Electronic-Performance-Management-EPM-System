using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{

  public partial class EpmUser
  {
    protected override IValidator GetValidator()
    {
      return new EpmUserValidator();
    }

    class EpmUserValidator: AbstractValidator<EpmUser>
    {
      public EpmUserValidator()
      {
        RuleFor(x => x.ServiceNumber).NotEmpty().WithMessage("Service number is required.");
        RuleFor(x => x.PasswordHash).NotEmpty().WithMessage("Password is required.");
      } 
    }
  }
  
}
