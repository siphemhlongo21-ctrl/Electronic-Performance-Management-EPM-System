using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public class BusinessRuleException : Exception
  {
    private readonly IEnumerable<string> _errors;

    public IEnumerable<string> Errors
    {
      get
      {
        return _errors;
      }
    }
    public BusinessRuleException(string message)
      : base(message)
    {
      if (_errors != null)
      {
        _errors.ToList().Add(message);
      }
      else
      {
        _errors = new List<string>();
        _errors.ToList().Add(message);
      }
    }
    public BusinessRuleException(IEnumerable<string> errors): base(String.Join(",", errors))
    {
      if (errors.Any())
      {
        _errors =  errors ?? errors;     
        
        
      }
    }
  }
}
