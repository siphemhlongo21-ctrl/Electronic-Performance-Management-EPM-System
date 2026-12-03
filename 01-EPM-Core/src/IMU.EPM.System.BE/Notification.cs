using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public class Notification
  {
    public IEnumerable<string> To { get; set; }
    public string From { get; set; }
    public IEnumerable<string> Cc { get; set; }
    public IEnumerable<string> Bcc { get; set; }
    public string Subject { get; set; }
    public string Body { get; set; }
    public List<Attachment> Attachments { get; set; }
    public Notification()
    {
      Attachments = new List<Attachment>();
    }
  }
}
