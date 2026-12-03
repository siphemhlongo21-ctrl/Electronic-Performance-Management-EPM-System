using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMU.EPM.Training.Tool.Controls
{
  public partial class Search : System.Web.UI.UserControl
  {
    public delegate void EmployeeFoundHandler(EmployeeFoundArg args);
    public event EmployeeFoundHandler EmployeeFound;
    protected void Page_Load(object sender, EventArgs e)
    {
      lblHeader.Text = Header;
    }
    public string Header { get; set; }
    public void Clear()
    {
      ClearControls();
    }
    public void ClearAll()
    {
      ClearControls();
      gdFoundEmployees.DataSource = null;
      gdFoundEmployees.DataBind();
      gdSelectedEmployee.DataSource = null;
      gdSelectedEmployee.DataBind();
    }
    protected void rdSearchBy_SelectedIndexChanged(object sender, EventArgs e)
    {
      ClearControls();
      if (rdSearchBy.SelectedItem == rdSearchBy.Items.FindByValue("rdiServiceNumber"))
      {
        dvServiceNumber.Visible = true;
        dvFullName.Visible = false;
        
      }
      else
      {
        dvServiceNumber.Visible = false;
        dvFullName.Visible = true;
      }
    }

    private void ClearControls()
    {
      lblAlert.Text = string.Empty;
      txtFirstName.Text = string.Empty;
      txtSurname.Text = string.Empty;
      txtServiceNumber.Text = string.Empty;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
      var data = new Data.Data();
      var errors = new StringBuilder();
      lblAlert.Text = string.Empty;
      gdSelectedEmployee.Visible = false;
      if (rdSearchBy.SelectedItem == rdSearchBy.Items.FindByValue("rdiServiceNumber"))
      {
        if (String.IsNullOrWhiteSpace(txtServiceNumber.Text)) errors.Append("You need to enter the service number of the person you are searching for.");
      }
      else
      {
        if(String.IsNullOrWhiteSpace(txtFirstName.Text) || String.IsNullOrWhiteSpace(txtSurname.Text)) errors.Append("You need to enter first name and surname of the person you are searching for.");
      }

      if (!String.IsNullOrWhiteSpace(errors.ToString()))
      {
        lblAlert.Text = errors.ToString();
        return;
      }

      List<Employee> employees = null;
      if (rdSearchBy.SelectedItem == rdSearchBy.Items.FindByValue("rdiServiceNumber"))
      {
        Employee employee = data.GetEmployeeByServiceNumber(txtServiceNumber.Text);
        if (employee != null) employees = new List<Employee> { employee };        
      }
      else
      {
        employees = data.GetEmployeeByFullName(txtFirstName.Text, txtSurname.Text).Where(k => k != null).ToList();
        if (!employees.Any()) employees = null;
      }
      if (employees == null) lblAlert.Text = "Employee not found.";
      BindEmployees(employees);
    }

    private void BindEmployees(List<Employee> employees)
    {    
      if(employees == null)
      {
        OnFoundEmployee(new EmployeeFoundArg());
        return;
      }
      gdFoundEmployees.DataSource = employees;
      gdFoundEmployees.DataBind();
      gdFoundEmployees.Visible = true;
    }

    private void DisplayEmployee(Employee employee)
    {
      if (employee == null) return;
      gdSelectedEmployee.DataSource = new List<Employee> { employee };
      gdSelectedEmployee.DataBind();
      gdSelectedEmployee.Visible = true;
    }

    protected void OnFoundEmployee(EmployeeFoundArg arg)
    {
      DisplayEmployee(arg.Employee);
      if (EmployeeFound != null) EmployeeFound(arg);
    }

    protected void gdFoundEmployees_RowCommand(object sender, GridViewCommandEventArgs e)
    {
      if (String.Compare(e.CommandName, "SelectedEmployee", StringComparison.InvariantCultureIgnoreCase) != 0) return;
      if (e.CommandArgument == null) return;
      Employee selectedEmployee = Newtonsoft.Json.JsonConvert.DeserializeObject<Employee>(e.CommandArgument.ToString());
      gdFoundEmployees.Visible = false;
      OnFoundEmployee(new EmployeeFoundArg { Employee = selectedEmployee });
    }
  }
}