using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service
{
  public class BusinessRuleViolation: ApplicationException
  {
    public List<string> Errors { get; private set; }
    public BusinessRuleViolation()
    {
      Errors = new List<string>();
    }

    public BusinessRuleViolation(Exception exception) : base("Business rule violation", exception) //TODO:: reomve string
    {

    }

    public BusinessRuleViolation(string message) : base(message)
    {
      if (message == null) throw new ArgumentNullException(nameof(message));
      Errors = new List<string>() { message };
    }
    public BusinessRuleViolation(List<string> errors)
    {
      if (errors == null) throw new ArgumentNullException(nameof(errors));
      Errors = errors;
    }
  }
}
