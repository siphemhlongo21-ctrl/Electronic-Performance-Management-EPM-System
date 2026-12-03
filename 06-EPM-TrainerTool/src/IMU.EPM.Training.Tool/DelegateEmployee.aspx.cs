using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMU.EPM.Training.Tool
{
  public partial class DelegateEmployee : System.Web.UI.Page
  {
    protected void Page_Load(object sender, EventArgs e)
    {
      lblAlert.Text = string.Empty;
      lblMsg.Text = string.Empty;
    }
    const string MANAGER = "MANAGER";
    protected void ucSearchManager_EmployeeFound(EmployeeFoundArg arg)
    {
      ucSearchEmployee.Visible = false;
      Session[MANAGER] = arg.Employee;
      if (arg.Employee == null) return;
      ucSearchEmployee.Visible = true;
      ucSearchManager.Clear();
    }
    const string DELEGATEE = "EMPLOYEE";
    protected void ucSearchEmployee_EmployeeFound(EmployeeFoundArg arg)
    {
      chklActions.Visible = false;
      Session[DELEGATEE] = arg.Employee;
      if (arg.Employee == null) return;      
      chklActions.Visible = true;
      ucSearchEmployee.Clear();
    }

    protected void chklActions_SelectedIndexChanged(object sender, EventArgs e)
    {
      btnDelegate.Visible = false;
      if (chklActions.Items.OfType<ListItem>().Any(i => i.Selected == true)) btnDelegate.Visible = true;
    }

    protected void btnDelegate_Click(object sender, EventArgs e)
    {
      if(Session[MANAGER] == null)
      {
        lblAlert.Text = "No manager selected";
        return;
      }
      if (Session[DELEGATEE] == null)
      {
        lblAlert.Text = "No delegate selected";
        return;
      }
      var manager = (Employee)Session[MANAGER];
      var delegatee = (Employee)Session[DELEGATEE];
      if(String.Compare(manager.ServiceNumber, delegatee.ServiceNumber, StringComparison.InvariantCultureIgnoreCase) == 0)
      {
        lblAlert.Text = "Manager and delegatee cannot be the same person.";
        return;
      }
      var data = new Data.Data();
      data.RemoveMyDelegatee(manager.ServiceNumber);
      var delegationTypeIds = chklActions
        .Items
        .OfType<ListItem>()
        .Where(i => i.Selected == true)
        .Select(i => Int32.Parse(i.Value))
        .ToList();
      data.AddMyDelegatee(manager.ServiceNumber, delegatee.ServiceNumber, delegationTypeIds);
      lblMsg.Text = "Employee Delegated";
      clearControls();
    }
    
    private void clearControls()
    {
      btnDelegate.Visible = false;
      foreach(ListItem item in chklActions.Items)
      {
        item.Selected = false;
      }
      chklActions.Visible = false;
      ucSearchEmployee.ClearAll();
      ucSearchEmployee.Visible = false;
      ucSearchManager.ClearAll();
    }
  }
}