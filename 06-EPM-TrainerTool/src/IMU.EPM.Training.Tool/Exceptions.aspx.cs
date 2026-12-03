using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMU.EPM.Training.Tool
{
  public partial class Exceptions : System.Web.UI.Page
  {
    protected void Page_Load(object sender, EventArgs e)
    {
      lblAlert.Text = string.Empty;
      lblMsg.Text = string.Empty;
    }
    const string SelectedEmployee = "EMPLOYEE";
    protected void ucSearch_EmployeeFound(EmployeeFoundArg arg)
    {
      btnAddExceptions.Visible = false;
      Session[SelectedEmployee] = arg.Employee;
      if (arg.Employee == null) return;
      if (!arg.Employee.IsManager.HasValue || arg.Employee.IsManager.Value == false)
      {
        lblAlert.Text = "The selected employee is not a manager.";
        Session[SelectedEmployee] = null;
        return;
      }
      btnAddExceptions.Visible = true;
    }


    protected void btnAddExceptions_Click(object sender, EventArgs e)
    {
      var employee = Session[SelectedEmployee] as Employee;
      if (employee == null)
      {
        lblAlert.Text = "No manager has been selected.";
        return;
      }
      var data = new Data.Data();
      data.DeleteMyExceptions(employee.ServiceNumber);
      data.AddMyExceptions(employee.ServiceNumber);
      lblMsg.Text = "Exceptions for manager have been added.";
      ucSearch.ClearAll();
      btnAddExceptions.Visible = false;
    }
  }
}