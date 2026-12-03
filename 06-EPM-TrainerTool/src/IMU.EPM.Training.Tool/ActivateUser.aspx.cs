using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMU.EPM.Training.Tool
{
  public partial class ActivateUser : System.Web.UI.Page
  {
    protected void Page_Load(object sender, EventArgs e)
    {
      lblAlert.Text = string.Empty;
      lblMsg.Text = string.Empty;
    }

    protected void ucSearch_EmployeeFound(EmployeeFoundArg arg)
    {
      if (arg.Employee == null) return;
      var data = new Data.Data();
      Employee employee = arg.Employee;
      EpmUser user = data.GetUser(employee.ServiceNumber);
      if(user == null)
      {
        lblAlert.Text = "User not found. User is not registered on EPM.";
        return;
      }
      data.ActivateUser(user);
      lblMsg.Text = "User is now activated.";
      ucSearch.Clear();
    }
  }
}