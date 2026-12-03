using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMU.EPM.Training.Tool
{
  public partial class _Default : Page
  {
    protected void Page_Load(object sender, EventArgs e)
    {
      Response.Redirect("~/UpdateEmployee.aspx", true);
    }
  }
}