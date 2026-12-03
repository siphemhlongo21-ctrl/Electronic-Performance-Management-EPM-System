using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public partial class Schedule
  {
    protected override IValidator GetValidator()
    {
      return new ScheduleValidator();
    }
    class ScheduleValidator: AbstractValidator<Schedule>
    {
      public ScheduleValidator()
      {
        RuleFor(s => s.ServiceNumber).NotEmpty().WithMessage("The service number of employee envited to a meeting is required.");
        RuleFor(s => s.ManagerServiceNumber).NotEmpty().WithMessage("The service number of employee scheduling to the meeting is required.");
        RuleFor(s => s.Title).NotEmpty().WithMessage("The meeting title is required.");
        RuleFor(s => s.Notification).NotEmpty().WithMessage("The meeting agenda is required.");
        RuleFor(s => s.Location).NotEmpty().WithMessage("The meeting location is required.");
        RuleFor(s => s.DateFrom).GreaterThanOrEqualTo(DateTime.Now).WithMessage("The meeting cannot be schedulled for a time that has passed.");
        RuleFor(s => s.DateTo).GreaterThan(s => s.DateFrom).WithMessage("The meeting end time be later than the start time.");
        RuleFor(s => s.DateScheduled).NotEmpty().WithMessage("The date meeting was created is required.");
      }
    }
  }
}
