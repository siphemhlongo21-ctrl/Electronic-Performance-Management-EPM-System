using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IMU.EPM.System.Api.Helpers
{
  public static class Constants
  {
    public static string ManagerRole => "Manager";
    public static string DelegateRole => "Delegate";
    public static string[] AllowedFileExtensions => new[] {".gif", ".jpeg", ".jpg",".bitmap",".png",".doc",".docx", ".xls", ".xlsx", ".pdf",".txt", ".zip", ".msg" };
  }
}