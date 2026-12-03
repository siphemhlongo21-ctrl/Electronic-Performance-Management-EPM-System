using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service
{
  public class CalendarFile
  {
    private readonly string _title;
    private readonly string _location;
    private readonly DateTime _startTime;
    private readonly DateTime _endTime;
    private readonly string _organizerName;
    private readonly string _organizerEmail;
    public CalendarFile(string title, string location, string organizerName, string organizerEmail, DateTime startTime, DateTime endTime)
    {
      if (startTime > endTime) throw new Exception("VCSFile: Attempt to initialize a calendar event start date after the end date.");
      _title = title;
      _startTime = startTime;
      _endTime = endTime;
      _location = location;
      _organizerName = organizerName;
      _organizerEmail = organizerEmail;
    }

    public override string ToString()
    {
      StringBuilder calEvent = new StringBuilder();

      calEvent.AppendLine("BEGIN:VCALENDAR");
      calEvent.AppendLine("VERSION:2.0");
      calEvent.AppendLine("BEGIN:VEVENT");
      calEvent.AppendLine("X-MICROSOFT-CDO-BUSYSTATUS:BUSY");
      calEvent.AppendLine("DTSTART:" + _startTime.ToUniversalTime().ToString("yyyyMMddThhmmssZ"));
      calEvent.AppendLine("DTEND:" + _endTime.ToUniversalTime().ToString("yyyyMMddThhmmssZ"));
      calEvent.AppendLine("SUMMARY;ENCODING=QUOTED-PRINTABLE:" + _title);
      calEvent.AppendLine("LOCATION;ENCODING=QUOTED-PRINTABLE:" + _location);
      calEvent.AppendLine(String.Format("ORGANIZER;CN=\"{0}\":mailto:{1}", _organizerName, _organizerEmail));
      calEvent.AppendLine("BEGIN:VALARM");
      calEvent.AppendLine("ACTION:DISPLAY");
      calEvent.AppendLine("DESCRIPTION:REMINDER");
      calEvent.AppendLine("TRIGGER;RELATED=START:-PT00H15M00S");
      calEvent.AppendLine("END:VALARM");
      calEvent.AppendLine("END:VEVENT");
      calEvent.AppendLine("END:VCALENDAR");
      return calEvent.ToString();
    }
  }
}
