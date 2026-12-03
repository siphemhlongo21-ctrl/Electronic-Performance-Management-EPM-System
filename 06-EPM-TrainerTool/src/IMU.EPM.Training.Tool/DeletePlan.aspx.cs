using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMU.EPM.Training.Tool
{
  public partial class DeletePlan : System.Web.UI.Page
  {
    protected void Page_Load(object sender, EventArgs e)
    {
      lblAlert.Text = string.Empty;
      lblMsg.Text = string.Empty;
    }

    const string SELECTEDEMPLOYEE = "EMPLOYEE";
    protected void ucSearchEmployee_EmployeeFound(EmployeeFoundArg arg)
    {
      btnDelete.Visible = false;
      Session[SELECTEDEMPLOYEE] = arg.Employee;
      if (arg.Employee == null) return;
      btnDelete.Visible = true;
      ucSearchEmployee.Clear();
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
      var data = new Data.Data();
      if (rdDeleteCriteria.SelectedItem == rdDeleteCriteria.Items.FindByValue("One"))
      {
        Employee employee = Session[SELECTEDEMPLOYEE] as Employee;
        if (employee != null) data.DeleteMyPlan(employee.ServiceNumber);
      }
      else
      {
        data.DeleteAllPlans();
      }
      ucSearchEmployee.ClearAll();
      ucSearchEmployee.Visible = true;
      btnDelete.Visible = false;     
      lblMsg.Text = "Plan(s) Deleted";
      rdDeleteCriteria.SelectedIndex = 0;
      rdDeleteCriteria_SelectedIndexChanged(this, null);
    }

    protected void rdDeleteCriteria_SelectedIndexChanged(object sender, EventArgs e)
    {
      Session[SELECTEDEMPLOYEE] = null;
      btnDelete.Visible = false;
      ucSearchEmployee.ClearAll();
      ucSearchEmployee.Visible = false;
      btnDelete.Text = "Delete";
      if (rdDeleteCriteria.SelectedItem == rdDeleteCriteria.Items.FindByValue("One")) ucSearchEmployee.Visible = true;
      if (rdDeleteCriteria.SelectedItem == rdDeleteCriteria.Items.FindByValue("All"))
      {
        btnDelete.Visible = true;
        btnDelete.Text = "Delete All";
      }
    }
  }
}