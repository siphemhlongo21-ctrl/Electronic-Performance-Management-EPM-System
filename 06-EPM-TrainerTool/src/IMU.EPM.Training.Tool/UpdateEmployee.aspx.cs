using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMU.EPM.Training.Tool
{
  public partial class UpdateEmployee : System.Web.UI.Page
  {
    protected void Page_Load(object sender, EventArgs e)
    {
      lblMessage.Text = string.Empty;
      if (!IsPostBack)
      {
        
      }
    }
    
    const string SelectedEmployee = "EMPLOYEE";
    protected void ctrlSearch_EmployeeFound(EmployeeFoundArg arg)
    {
      ClearControls();
      Session[SelectedEmployee] = arg.Employee;      
      if (arg.Employee == null) return;
      var employee = arg.Employee;
      txtEmail.Text = employee.Email;
      chkManager.Checked = employee.IsManager ?? true;
      txtManagerServiceNumber.Text = employee.ManagerServiceNumber;
      dvUpdate.Visible = true;
      btnUpdate.Visible = true;
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
      var employee = Session[SelectedEmployee] as Employee;

      if (employee == null)
      {
        lblAlert.Text = "Cannot update. No employee has been selected.";
        return;
      }

      employee.Email = txtEmail.Text;
      employee.IsManager = chkManager.Checked;
      employee.ManagerServiceNumber = txtManagerServiceNumber.Text;
      var data = new Data.Data();
      data.UpdateEmployee(employee);
      lblMessage.Text = "Employee updated.";
    }

    private void ClearControls()
    {
      txtEmail.Text = string.Empty;
      chkManager.Checked = false;
      btnUpdate.Visible = false;
      dvUpdate.Visible = false;
    }
  }
}